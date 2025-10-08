using FluentValidation;
using NewsSite.Models;

namespace NewsSite.Validators;

public class NewsValidator : AbstractValidator<News>
{
    public NewsValidator(IValidator<NewsTranslation> translationValidator)
    {
        RuleFor(n => n.ImageUrl).NotEmpty().WithMessage("ImageUrl is required");
        RuleForEach(n => n.Translations).SetValidator(translationValidator);
    }
}