namespace NewsSite.ErrorContext;

public static class Errors
{
    public static class News
    {
        public static Error NotFound(int id)
        {
            var info = id == null ? "" : $" (Id: {id})";
            return Error.NotFound(
                "news.not.found",
                $"News article not found{info}"
            );
        }

        public static Error Database(string message)
        {
            return Error.Failure(
                "news.database.error",
                message
            );
        }

        public static Error InvalidCount(int count)
        {
            return Error.Validation(
                "news.invalid.count",
                $"Count must be a positive number. Provided: {count}"
            );
        }

        // public static Error TitleIsRequired() =>
        //     Error.Validation("news.title.required", "News title is required");
        //
        // public static Error ContentIsRequired() =>
        //     Error.Validation("news.content.required", "News content is required");
        //
        // public static Error AlreadyExists(string title) =>
        //     Error.Conflict("news.already.exists", $"News with title '{title}' already exists");
    }
}