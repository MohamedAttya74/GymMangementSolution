using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymMangement.BLL.Common
{
    public sealed record Result(bool success, string? error = null , ResultKind Kind = ResultKind.Ok)
    {
        public static Result Ok() => new Result(success: true);

        public static Result Fail(string error, ResultKind kind = ResultKind.Conflict) => new Result(false, error, kind);

        public static Result NotFound(string error = "NotFound") => new Result(false, error, ResultKind.NotFound);
        public static Result Validation(string error ) => new Result(false, error, ResultKind.ValidationFailed);

    }

    public sealed record Result<T>(bool success, T? Value , string? error = null, ResultKind Kind = ResultKind.Ok)
    {
        public static Result<T> Ok(T Value) => new Result<T>(success: true, Value);

        public static Result<T> Fail(string error  , ResultKind kind = ResultKind.Conflict) => new Result<T>(false, default, error, kind);

        public static Result<T> NotFound(string error = "NotFound") => new Result<T>(false, default, error, ResultKind.NotFound);
        public static Result<T> Validation(string error) => new Result<T>(false, default, error, ResultKind.ValidationFailed);
    }

}
