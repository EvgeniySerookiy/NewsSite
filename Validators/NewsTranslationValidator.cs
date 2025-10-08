using FluentValidation;
using NewsSite.Models;

namespace NewsSite.Validators;

public class NewsTranslationValidator :  AbstractValidator<NewsTranslation>
{
    public NewsTranslationValidator()
    {
        RuleFor(n => n.Language).NotEmpty().WithMessage("Language is required");
        RuleFor(n => n.Title).NotEmpty().WithMessage("Title is required");
        RuleFor(n => n.Subtitle).NotEmpty().WithMessage("Subtitle is required");
        RuleFor(n => n.Text).NotEmpty().WithMessage("Text is required");
    }
}