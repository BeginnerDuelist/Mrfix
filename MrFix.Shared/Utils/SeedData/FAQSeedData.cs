namespace MrFix.Shared.Utils.SeedData;

using MrFix.Shared.Models.Tables;

public static class FaqSeedData
{
    public static readonly FAQ[] DefaultFaqs =
    [
        new FAQ
        {
            FaqId = 1,
            Question = "How do I request a service quote?",
            Answer = "You can request a quote by filling out our online form. Simply select your region, provide job details, and enter your contact information. Our team will review your request and contact you within 24 hours.",
            DisplayOrder = 1,
            CreatedAtUtc = DateTime.SpecifyKind(new DateTime(2024, 1, 1, 0, 0, 0), DateTimeKind.Utc)
        },
        new FAQ
        {
            FaqId = 2,
            Question = "What areas do you service?",
            Answer = "We currently service multiple regions across the country. You can select your region when requesting a quote, and we'll match you with qualified service providers in your area.",
            DisplayOrder = 2,
            CreatedAtUtc = DateTime.SpecifyKind(new DateTime(2024, 1, 2, 0, 0, 0), DateTimeKind.Utc)
        },
        new FAQ
        {
            FaqId = 3,
            Question = "How long does it take to get a response?",
            Answer = "We aim to respond to all quote requests within 24 hours. During peak times, it may take up to 48 hours. For urgent requests, please contact us directly via phone.",
            DisplayOrder = 3,
            CreatedAtUtc = DateTime.SpecifyKind(new DateTime(2024, 1, 3, 0, 0, 0), DateTimeKind.Utc)
        },
        new FAQ
        {
            FaqId = 4,
            Question = "Are your service providers licensed and insured?",
            Answer = "Yes, all service providers in our network are verified, licensed, and fully insured. We conduct thorough background checks and verify credentials before adding providers to our platform.",
            DisplayOrder = 4,
            CreatedAtUtc = DateTime.SpecifyKind(new DateTime(2024, 1, 4, 0, 0, 0), DateTimeKind.Utc)
        },
        new FAQ
        {
            FaqId = 5,
            Question = "What payment methods do you accept?",
            Answer = "We accept various payment methods including credit cards, debit cards, and bank transfers. Payment terms are discussed with your service provider before work begins.",
            DisplayOrder = 5,
            CreatedAtUtc = DateTime.SpecifyKind(new DateTime(2024, 1, 5, 0, 0, 0), DateTimeKind.Utc)
        },
        new FAQ
        {
            FaqId = 6,
            Question = "Can I cancel or reschedule my service appointment?",
            Answer = "Yes, you can cancel or reschedule your appointment by contacting your service provider directly or through our platform. Please provide at least 24 hours notice when possible.",
            DisplayOrder = 6,
            CreatedAtUtc = DateTime.SpecifyKind(new DateTime(2024, 1, 6, 0, 0, 0), DateTimeKind.Utc)
        },
        new FAQ
        {
            FaqId = 7,
            Question = "Do you offer emergency services?",
            Answer = "Yes, we have service providers available for emergency situations. Please indicate the urgency of your request when submitting a quote, and we'll prioritize your request accordingly.",
            DisplayOrder = 7,
            CreatedAtUtc = DateTime.SpecifyKind(new DateTime(2024, 1, 7, 0, 0, 0), DateTimeKind.Utc)
        },
        new FAQ
        {
            FaqId = 8,
            Question = "What if I'm not satisfied with the service?",
            Answer = "Your satisfaction is our priority. If you're not happy with the service provided, please contact us immediately. We'll work with you and the service provider to resolve any issues.",
            DisplayOrder = 8,
            CreatedAtUtc = DateTime.SpecifyKind(new DateTime(2024, 1, 8, 0, 0, 0), DateTimeKind.Utc)
        }
    ];
}

