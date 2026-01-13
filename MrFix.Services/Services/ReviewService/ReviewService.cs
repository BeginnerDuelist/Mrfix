namespace MrFix.Services.Services.ReviewService;

using MrFix.Services.Services.FileStorageService;
using MrFix.Shared.Constants;
using MrFix.Shared.Models.Dto.Common;
using MrFix.Shared.Models.Dto.Professional;
using MrFix.Shared.Models.Dto.Review;
using MrFix.Shared.Models.Tables;
using MrFix.Repositories_.Repositories.ProfessionalRepository;
using MrFix.Repositories_.Repositories.ReviewRepository;
using MrFix.Repositories_.Repositories.UnitOfWork;
using Microsoft.Extensions.Logging;
using Microsoft.AspNetCore.Http;

public class ReviewService(
    IReviewRepository reviewRepository,
    IProfessionalRepository professionalRepository,
    IFileStorageService fileStorageService,
    IUnitOfWork unitOfWork,
    ILogger<ReviewService> logger) : IReviewService
{
    private readonly IReviewRepository _reviewRepository = reviewRepository;
    private readonly IProfessionalRepository _professionalRepository = professionalRepository;
    private readonly IFileStorageService _fileStorageService = fileStorageService;
    private readonly IUnitOfWork _unitOfWork = unitOfWork;
    private readonly ILogger<ReviewService> _logger = logger;

    public async Task<GetReviewDto?> GetByIdAsync(int reviewId, CancellationToken cancellationToken)
    {
        return await _reviewRepository.GetByIdAsync(reviewId, cancellationToken);
    }

    public async Task<PaginatedResponse<GetReviewDto>> GetByProfessionalAsync(int professionalProfileId, ReviewSearchDto search, CancellationToken cancellationToken)
    {
        search.ProfessionalProfileId = professionalProfileId;
        return await _reviewRepository.GetByProfessionalAsync(professionalProfileId, search, cancellationToken);
    }

    public async Task<(bool success, GetReviewDto? data, Dictionary<string, string>? errors)> CreateAsync(
        int userId, CreateReviewDto dto, CancellationToken cancellationToken)
    {
        Dictionary<string, string> errors = new();

        try
        {
            GetProfessionalProfileDto? professional = await _professionalRepository.GetByIdAsync(dto.ProfessionalProfileId, cancellationToken);
            if (professional == null)
            {
                errors.Add(nameof(dto.ProfessionalProfileId), ErrorCodes.Review.ProfessionalNotFound);
                return (false, null, errors);
            }

            List<(string storageReference, string fileName)> attachmentData = new();
            if (dto.Attachments != null && dto.Attachments.Any())
            {
                foreach (IFormFile file in dto.Attachments)
                { 
                    if (file.Length > 0)
                    {
                        using MemoryStream memoryStream = new();
                        await file.CopyToAsync(memoryStream, cancellationToken);
                        byte[] fileBytes = memoryStream.ToArray();

                        string? storageReference = await _fileStorageService.SaveReviewAttachmentAsync(file.FileName, fileBytes);
                        if (storageReference != null)
                        {
                            attachmentData.Add((storageReference, file.FileName));
                        }
                    }
                }
            }

            await _unitOfWork.BeginTransactionAsync(cancellationToken);

            Review review = await _reviewRepository.CreateAsync(userId, dto, attachmentData, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            await _unitOfWork.CommitTransactionAsync(cancellationToken);

            GetReviewDto? result = await _reviewRepository.GetByIdAsync(review.ReviewId, cancellationToken);

            return (true, result, null);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating review for professional {ProfessionalProfileId}", dto.ProfessionalProfileId);
            errors.Add(nameof(dto.Rating), ErrorCodes.Review.SubmitFailed);
            return (false, null, errors);
        }
    }

    public async Task<(bool success, Dictionary<string, string>? errors)> AddProfessionalResponseAsync(
        int reviewId, int userId, string response, CancellationToken cancellationToken)
    {
        Dictionary<string, string> errors = new();

        try
        {
            await _unitOfWork.BeginTransactionAsync(cancellationToken);

            GetReviewDto? review = await _reviewRepository.GetByIdAsync(reviewId, cancellationToken);
            if (review == null)
            {
                await _unitOfWork.RollbackTransactionAsync(cancellationToken);
                errors.Add(nameof(reviewId), ErrorCodes.Review.ReviewNotFound);
                return (false, errors);
            }

            ProfessionalProfile? profile = await _professionalRepository.GetByUserIdAsync(userId, cancellationToken);
            if (profile == null || profile.ProfessionalProfileId != review.ProfessionalProfileId)
            {
                await _unitOfWork.RollbackTransactionAsync(cancellationToken);
                errors.Add(nameof(userId), ErrorCodes.Common.Forbidden);
                return (false, errors);
            }

            bool success = await _reviewRepository.AddProfessionalResponseAsync(reviewId, response, cancellationToken);

            await _unitOfWork.CommitTransactionAsync(cancellationToken);

            return success ? (true, null) : (false, errors);
            
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error adding professional response to review {ReviewId}", reviewId);
            errors.Add(nameof(AddProfessionalResponseDto.Response), ErrorCodes.Review.ResponseFailed);
            await _unitOfWork.RollbackTransactionAsync(cancellationToken);
            return (false, errors);
        }
    }

    public async Task<(bool success, Dictionary<string, string>? errors)> VoteHelpfulAsync(
        int reviewId, int userId, CancellationToken cancellationToken)
    {
        Dictionary<string, string> errors = new();

        try
        {
            await _unitOfWork.BeginTransactionAsync(cancellationToken);

            bool success = await _reviewRepository.VoteHelpfulAsync(reviewId, userId, cancellationToken);
            if (!success)
            {
                await _unitOfWork.RollbackTransactionAsync(cancellationToken);
                errors.Add(nameof(reviewId), ErrorCodes.Review.AlreadyVoted);
                return (false, errors);
            }

            await _unitOfWork.SaveChangesAsync(cancellationToken);
            await _unitOfWork.CommitTransactionAsync(cancellationToken);

            return (true, null);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error voting helpful on review {ReviewId}", reviewId);
            errors.Add(nameof(reviewId), ErrorCodes.Review.VoteFailed);
            await _unitOfWork.RollbackTransactionAsync(cancellationToken);
            return (false, errors);
        }
    }
}



