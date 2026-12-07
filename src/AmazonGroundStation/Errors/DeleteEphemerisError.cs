using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AmazonGroundStation.Core.ErrorResponse;
using AmazonGroundStation.Core.Models;
using AmazonGroundStation.Models;

namespace AmazonGroundStation.Errors;

public sealed class DeleteEphemerisError : ApiError
{
    private readonly Optional<DependencyException> _dependencyExceptionValue;

    private readonly Optional<InvalidParameterException> _invalidParameterExceptionValue;

    private readonly Optional<ResourceInUseException> _resourceInUseExceptionValue;

    private readonly Optional<ResourceNotFoundException> _resourceNotFoundExceptionValue;

    private DeleteEphemerisError(Optional<DependencyException> dependencyExceptionValue,
        Optional<InvalidParameterException> invalidParameterExceptionValue,
        Optional<ResourceInUseException> resourceInUseExceptionValue,
        Optional<ResourceNotFoundException> resourceNotFoundExceptionValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _dependencyExceptionValue = dependencyExceptionValue;
        _invalidParameterExceptionValue = invalidParameterExceptionValue;
        _resourceInUseExceptionValue = resourceInUseExceptionValue;
        _resourceNotFoundExceptionValue = resourceNotFoundExceptionValue;
    }

    private static DeleteEphemerisError AsDependencyException(DependencyException value) =>
        new(Optional<DependencyException>.Some(value), default, default, default, default);

    private static DeleteEphemerisError AsInvalidParameterException(InvalidParameterException value) =>
        new(default, Optional<InvalidParameterException>.Some(value), default, default, default);

    private static DeleteEphemerisError AsResourceInUseException(ResourceInUseException value) =>
        new(default, default, Optional<ResourceInUseException>.Some(value), default, default);

    private static DeleteEphemerisError AsResourceNotFoundException(ResourceNotFoundException value) =>
        new(default, default, default, Optional<ResourceNotFoundException>.Some(value), default);

    private static DeleteEphemerisError AsFallback(RawError value) =>
        new(default, default, default, default, Optional<RawError>.Some(value));

    public bool TryGetDependencyException([NotNullWhen(true)] out DependencyException? value) =>
        _dependencyExceptionValue.TryGetValue(out value);

    public bool TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value) =>
        _invalidParameterExceptionValue.TryGetValue(out value);

    public bool TryGetResourceInUseException([NotNullWhen(true)] out ResourceInUseException? value) =>
        _resourceInUseExceptionValue.TryGetValue(out value);

    public bool TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value) =>
        _resourceNotFoundExceptionValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<DependencyException, TResult> onDependencyException,
        Func<InvalidParameterException, TResult> onInvalidParameterException,
        Func<ResourceInUseException, TResult> onResourceInUseException,
        Func<ResourceNotFoundException, TResult> onResourceNotFoundException,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetDependencyException(out var dependencyExceptionValue) => onDependencyException(
                dependencyExceptionValue),
            _ when TryGetInvalidParameterException(
                out var invalidParameterExceptionValue) => onInvalidParameterException(invalidParameterExceptionValue),
            _ when TryGetResourceInUseException(out var resourceInUseExceptionValue) => onResourceInUseException(
                resourceInUseExceptionValue),
            _ when TryGetResourceNotFoundException(
                out var resourceNotFoundExceptionValue) => onResourceNotFoundException(resourceNotFoundExceptionValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(DeleteEphemerisError)} holds no value.")
        };

    public void Match(Action<DependencyException> onDependencyException,
        Action<InvalidParameterException> onInvalidParameterException,
        Action<ResourceInUseException> onResourceInUseException,
        Action<ResourceNotFoundException> onResourceNotFoundException,
        Action<RawError> otherwise)
    {
        if (TryGetDependencyException(out var dependencyExceptionValue)) onDependencyException(
            dependencyExceptionValue);
        else if (TryGetInvalidParameterException(out var invalidParameterExceptionValue)) onInvalidParameterException(
            invalidParameterExceptionValue);
        else if (TryGetResourceInUseException(out var resourceInUseExceptionValue)) onResourceInUseException(
            resourceInUseExceptionValue);
        else if (TryGetResourceNotFoundException(out var resourceNotFoundExceptionValue)) onResourceNotFoundException(
            resourceNotFoundExceptionValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(DeleteEphemerisError)} holds no value.");
    }

    private static Task<DeleteEphemerisError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            409 => response.Json<ResourceInUseException>().As(AsResourceInUseException),
            431 => response.Json<InvalidParameterException>().As(AsInvalidParameterException),
            434 => response.Json<ResourceNotFoundException>().As(AsResourceNotFoundException),
            531 => response.Json<DependencyException>().As(AsDependencyException),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<DeleteEphemerisError> Response { get; } = new(Create);
}
