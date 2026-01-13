namespace MrFix.Shared.Constants;

/// <summary>
/// Error codes for validation messages.
/// These codes are used for frontend localization (ro.json and ru.json).
/// Uses nameof() to ensure compile-time safety when renaming.
/// </summary>
public static class ErrorCodes
{
    /// <summary>
    /// Error codes for Professional Profile validation.
    /// </summary>
    public static class Professional
    {
        public const string BioMaxLength = nameof(Professional) + nameof(BioMaxLength);
        public const string ExperienceYearsRange = nameof(Professional) + nameof(ExperienceYearsRange);
        public const string HourlyRateRequired = nameof(Professional) + nameof(HourlyRateRequired);
        public const string ResponseTimeMaxLength = nameof(Professional) + nameof(ResponseTimeMaxLength);
        public const string CategoryIdsRequired = nameof(Professional) + nameof(CategoryIdsRequired);
        public const string CategoryIdInvalid = nameof(Professional) + nameof(CategoryIdInvalid);
        public const string ServiceAreasRequired = nameof(Professional) + nameof(ServiceAreasRequired);
        public const string DistrictIdRequired = nameof(Professional) + nameof(DistrictIdRequired);
        public const string LocalityIdInvalid = nameof(Professional) + nameof(LocalityIdInvalid);
        public const string SaveFailed = nameof(Professional) + nameof(SaveFailed);
        public const string ProfessionalProfileRequired = nameof(Professional) + nameof(ProfessionalProfileRequired);
    }

    /// <summary>
    /// Error codes for Job Request validation.
    /// </summary>
    public static class JobRequest
    {
        public const string CategoryIdRequired = nameof(JobRequest) + nameof(CategoryIdRequired);
        public const string TitleRequired = nameof(JobRequest) + nameof(TitleRequired);
        public const string TitleMaxLength = nameof(JobRequest) + nameof(TitleMaxLength);
        public const string DescriptionRequired = nameof(JobRequest) + nameof(DescriptionRequired);
        public const string DescriptionMaxLength = nameof(JobRequest) + nameof(DescriptionMaxLength);
        public const string DistrictIdRequired = nameof(JobRequest) + nameof(DistrictIdRequired);
        public const string LocalityIdInvalid = nameof(JobRequest) + nameof(LocalityIdInvalid);
        public const string AddressMaxLength = nameof(JobRequest) + nameof(AddressMaxLength);
        public const string BudgetInvalid = nameof(JobRequest) + nameof(BudgetInvalid);
        public const string UrgencyInvalid = nameof(JobRequest) + nameof(UrgencyInvalid);
        public const string PreferredDateFuture = nameof(JobRequest) + nameof(PreferredDateFuture);
        public const string StatusInvalid = nameof(JobRequest) + nameof(StatusInvalid);
        public const string CreateFailed = nameof(JobRequest) + nameof(CreateFailed);
        public const string JobRequestNotFound = nameof(JobRequest) + nameof(JobRequestNotFound);
        public const string PermissionDenied = nameof(JobRequest) + nameof(PermissionDenied);
        public const string UpdateFailed = nameof(JobRequest) + nameof(UpdateFailed);
        public const string DeleteFailed = nameof(JobRequest) + nameof(DeleteFailed);
        public const string NotAcceptingQuotes = nameof(JobRequest) + nameof(NotAcceptingQuotes);
    }

    /// <summary>
    /// Error codes for Quote Response validation.
    /// </summary>
    public static class Quote
    {
        public const string JobRequestIdRequired = nameof(Quote) + nameof(JobRequestIdRequired);
        public const string PriceRequired = nameof(Quote) + nameof(PriceRequired);
        public const string DescriptionMaxLength = nameof(Quote) + nameof(DescriptionMaxLength);
        public const string EstimatedDurationMaxLength = nameof(Quote) + nameof(EstimatedDurationMaxLength);
        public const string ValidUntilFuture = nameof(Quote) + nameof(ValidUntilFuture);
        public const string StatusInvalid = nameof(Quote) + nameof(StatusInvalid);
        public const string DeleteFailed = nameof(Quote) + nameof(DeleteFailed);
        public const string AddressDeleteFailed = nameof(Quote) + nameof(AddressDeleteFailed);
    }

    /// <summary>
    /// Error codes for Review validation.
    /// </summary>
    public static class Review
    {
        public const string ProfessionalProfileIdRequired = nameof(Review) + nameof(ProfessionalProfileIdRequired);
        public const string JobRequestIdInvalid = nameof(Review) + nameof(JobRequestIdInvalid);
        public const string RatingRange = nameof(Review) + nameof(RatingRange);
        public const string TitleMaxLength = nameof(Review) + nameof(TitleMaxLength);
        public const string CommentMaxLength = nameof(Review) + nameof(CommentMaxLength);
        public const string ResponseRequired = nameof(Review) + nameof(ResponseRequired);
        public const string ResponseMaxLength = nameof(Review) + nameof(ResponseMaxLength);
        public const string MaxAttachmentsExceeded = nameof(Review) + nameof(MaxAttachmentsExceeded);
        public const string AttachmentFileTooLarge = nameof(Review) + nameof(AttachmentFileTooLarge);
        public const string AttachmentFileTypeInvalid = nameof(Review) + nameof(AttachmentFileTypeInvalid);
        public const string AttachmentFileEmpty = nameof(Review) + nameof(AttachmentFileEmpty);
        public const string ProfessionalNotFound = nameof(Review) + nameof(ProfessionalNotFound);
        public const string SubmitFailed = nameof(Review) + nameof(SubmitFailed);
        public const string ReviewNotFound = nameof(Review) + nameof(ReviewNotFound);
        public const string ResponseFailed = nameof(Review) + nameof(ResponseFailed);
        public const string AlreadyVoted = nameof(Review) + nameof(AlreadyVoted);
        public const string VoteFailed = nameof(Review) + nameof(VoteFailed);
    }

    /// <summary>
    /// Error codes for Favorite validation.
    /// </summary>
    public static class Favorite
    {
        public const string ProfessionalProfileIdRequired = nameof(Favorite) + nameof(ProfessionalProfileIdRequired);
        public const string AddFailed = nameof(Favorite) + nameof(AddFailed);
        public const string RemoveFailed = nameof(Favorite) + nameof(RemoveFailed);
        public const string AlreadyExists = nameof(Favorite) + nameof(AlreadyExists);
    }

    /// <summary>
    /// Error codes for Authentication validation.
    /// </summary>
    public static class Auth
    {
        public const string EmailRequired = nameof(Auth) + nameof(EmailRequired);
        public const string EmailInvalid = nameof(Auth) + nameof(EmailInvalid);
        public const string PasswordRequired = nameof(Auth) + nameof(PasswordRequired);
        public const string PasswordMinLength = nameof(Auth) + nameof(PasswordMinLength);
        public const string PasswordUppercase = nameof(Auth) + nameof(PasswordUppercase);
        public const string PasswordLowercase = nameof(Auth) + nameof(PasswordLowercase);
        public const string PasswordDigit = nameof(Auth) + nameof(PasswordDigit);
        public const string PasswordSpecialChar = nameof(Auth) + nameof(PasswordSpecialChar);
        public const string ConfirmPasswordRequired = nameof(Auth) + nameof(ConfirmPasswordRequired);
        public const string PasswordMismatch = nameof(Auth) + nameof(PasswordMismatch);
        public const string FullNameRequired = nameof(Auth) + nameof(FullNameRequired);
        public const string FullNameMaxLength = nameof(Auth) + nameof(FullNameMaxLength);
        public const string PhoneInvalid = nameof(Auth) + nameof(PhoneInvalid);
    }

    /// <summary>
    /// Error codes for Category validation.
    /// </summary>
    public static class Category
    {
        public const string NameRoRequired = nameof(Category) + nameof(NameRoRequired);
        public const string NameRuRequired = nameof(Category) + nameof(NameRuRequired);
        public const string ParentCategoryIdInvalid = nameof(Category) + nameof(ParentCategoryIdInvalid);
        public const string SaveFailed = nameof(Category) + nameof(SaveFailed);
        public const string DeleteFailed = nameof(Category) + nameof(DeleteFailed);
    }

    /// <summary>
    /// Error codes for Company validation.
    /// </summary>
    public static class Company
    {
        public const string NameRequired = nameof(Company) + nameof(NameRequired);
        public const string RegionRequired = nameof(Company) + nameof(RegionRequired);
        public const string RatingRange = nameof(Company) + nameof(RatingRange);
        public const string SaveFailed = nameof(Company) + nameof(SaveFailed);
        public const string DeleteFailed = nameof(Company) + nameof(DeleteFailed);
    }

    /// <summary>
    /// Error codes for FAQ validation.
    /// </summary>
    public static class FAQ
    {
        public const string QuestionRequired = nameof(FAQ) + nameof(QuestionRequired);
        public const string AnswerRequired = nameof(FAQ) + nameof(AnswerRequired);
        public const string UpsertFailed = nameof(FAQ) + nameof(UpsertFailed);
        public const string DeleteFailed = nameof(FAQ) + nameof(DeleteFailed);
    }

    /// <summary>
    /// Error codes for Quote validation (old quote system).
    /// </summary>
    public static class QuoteOld
    {
        public const string RegionRequired = nameof(QuoteOld) + nameof(RegionRequired);
        public const string DistrictRequired = nameof(QuoteOld) + nameof(DistrictRequired);
        public const string DescriptionRequired = nameof(QuoteOld) + nameof(DescriptionRequired);
        public const string NameRequired = nameof(QuoteOld) + nameof(NameRequired);
        public const string PhoneRequired = nameof(QuoteOld) + nameof(PhoneRequired);
        public const string LocationRequired = nameof(QuoteOld) + nameof(LocationRequired);
        public const string StatusRequired = nameof(QuoteOld) + nameof(StatusRequired);
    }

    /// <summary>
    /// Error codes for Avatar validation.
    /// </summary>
    public static class Avatar
    {
        public const string FileRequired = nameof(Avatar) + nameof(FileRequired);
        public const string FileEmpty = nameof(Avatar) + nameof(FileEmpty);
        public const string FileTooLarge = nameof(Avatar) + nameof(FileTooLarge);
        public const string FileTypeInvalid = nameof(Avatar) + nameof(FileTypeInvalid);
        public const string UploadFailed = nameof(Avatar) + nameof(UploadFailed);
        public const string UpdateFailed = nameof(Avatar) + nameof(UpdateFailed);
        public const string DeleteFailed = nameof(Avatar) + nameof(DeleteFailed);
    }

    /// <summary>
    /// Common error codes for validation.
    /// </summary>
    public static class Common
    {
        public const string Required = nameof(Common) + nameof(Required);
        public const string GreaterThanZero = nameof(Common) + nameof(GreaterThanZero);
        public const string MaxLength = nameof(Common) + nameof(MaxLength);
        public const string Range = nameof(Common) + nameof(Range);
        public const string InvalidFormat = nameof(Common) + nameof(InvalidFormat);
        public const string InvalidEnum = nameof(Common) + nameof(InvalidEnum);
        public const string FutureDate = nameof(Common) + nameof(FutureDate);
        public const string NotFound = nameof(Common) + nameof(NotFound);
        public const string Unauthorized = nameof(Common) + nameof(Unauthorized);
        public const string Forbidden = nameof(Common) + nameof(Forbidden);
    }

    /// <summary>
    /// Error codes for User operations.
    /// </summary>
    public static class User
    {
        public const string NotFound = nameof(User) + nameof(NotFound);
        public const string UserNotFound = nameof(User) + nameof(UserNotFound);
        public const string UpdateFailed = nameof(User) + nameof(UpdateFailed);
        public const string DeleteFailed = nameof(User) + nameof(DeleteFailed);
        public const string ProfileUpdateFailed = nameof(User) + nameof(ProfileUpdateFailed);
        public const string UpdateProfileFailed = nameof(User) + nameof(UpdateProfileFailed);
        public const string PasswordIncorrect = nameof(User) + nameof(PasswordIncorrect);
        public const string EmailAlreadyExists = nameof(User) + nameof(EmailAlreadyExists);
        public const string ChangeEmailFailed = nameof(User) + nameof(ChangeEmailFailed);
        public const string ChangePasswordFailed = nameof(User) + nameof(ChangePasswordFailed);
        public const string UpdateStatusFailed = nameof(User) + nameof(UpdateStatusFailed);
    }

    /// <summary>
    /// Error codes for Role operations.
    /// </summary>
    public static class Role
    {
        public const string NotFound = nameof(Role) + nameof(NotFound);
        public const string RoleNotFound = nameof(Role) + nameof(RoleNotFound);
        public const string NameRequired = nameof(Role) + nameof(NameRequired);
        public const string NameAlreadyExists = nameof(Role) + nameof(NameAlreadyExists);
        public const string UpdateStatusFailed = nameof(Role) + nameof(UpdateStatusFailed);
        public const string UpdateFailed = nameof(Role) + nameof(UpdateFailed);
        public const string CreateFailed = nameof(Role) + nameof(CreateFailed);
        public const string DeleteFailed = nameof(Role) + nameof(DeleteFailed);
        public const string UpdatePermissionsFailed = nameof(Role) + nameof(UpdatePermissionsFailed);
    }

    /// <summary>
    /// Error codes for Location operations.
    /// </summary>
    public static class Location
    {
        public const string NotFound = nameof(Location) + nameof(NotFound);
        public const string SaveFailed = nameof(Location) + nameof(SaveFailed);
        public const string DeleteFailed = nameof(Location) + nameof(DeleteFailed);
        public const string DistrictCodeExists = nameof(Location) + nameof(DistrictCodeExists);
        public const string DistrictDeleteFailed = nameof(Location) + nameof(DistrictDeleteFailed);
        public const string DistrictNotFound = nameof(Location) + nameof(DistrictNotFound);
        public const string LocalityDeleteFailed = nameof(Location) + nameof(LocalityDeleteFailed);
    }

    /// <summary>
    /// Error codes for QuoteResponse operations.
    /// </summary>
    public static class QuoteResponse
    {
        public const string NotFound = nameof(QuoteResponse) + nameof(NotFound);
        public const string CreateFailed = nameof(QuoteResponse) + nameof(CreateFailed);
        public const string UpdateFailed = nameof(QuoteResponse) + nameof(UpdateFailed);
        public const string DeleteFailed = nameof(QuoteResponse) + nameof(DeleteFailed);
        public const string AlreadyQuoted = nameof(QuoteResponse) + nameof(AlreadyQuoted);
        public const string SubmitFailed = nameof(QuoteResponse) + nameof(SubmitFailed);
        public const string QuoteNotFound = nameof(QuoteResponse) + nameof(QuoteNotFound);
        public const string OnlyOwnQuotes = nameof(QuoteResponse) + nameof(OnlyOwnQuotes);
        public const string AcceptFailed = nameof(QuoteResponse) + nameof(AcceptFailed);
    }
}
