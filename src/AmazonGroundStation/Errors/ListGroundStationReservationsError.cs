using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AmazonGroundStation.Core.ErrorResponse;
using AmazonGroundStation.Core.Models;
using AmazonGroundStation.Models;

namespace AmazonGroundStation.Errors;

public sealed class ListGroundStationReservationsError : ApiError
{
    private readonly Optional<DependencyException> _dependencyExceptionValue;

    private readonly Optional<InvalidParameterException> _invalidParameterExceptionValue;

    private ListGroundStationReservationsError(Optional<DependencyException> dependencyExceptionValue,
        Optional<InvalidParameterException> invalidParameterExceptionValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _dependencyExceptionValue = dependencyExceptionValue;
        _invalidParameterExceptionValue = invalidParameterExceptionValue;
    }

    private static ListGroundStationReservationsError AsDependencyException(DependencyException value) =>
        new(Optional<DependencyException>.Some(value), default, default);

    private static ListGroundStationReservationsError AsInvalidParameterException(InvalidParameterException value) =>
        new(default, Optional<InvalidParameterException>.Some(value), default);

    private static ListGroundStationReservationsError AsFallback(RawError value) =>
        new(default, default, Optional<RawError>.Some(value));

    public bool TryGetDependencyException([NotNullWhen(true)] out DependencyException? value) =>
        _dependencyExceptionValue.TryGetValue(out value);

    public bool TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value) =>
        _invalidParameterExceptionValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<DependencyException, TResult> onDependencyException,
        Func<InvalidParameterException, TResult> onInvalidParameterException,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetDependencyException(out var dependencyExceptionValue) => onDependencyException(
                dependencyExceptionValue),
            _ when TryGetInvalidParameterException(
                out var invalidParameterExceptionValue) => onInvalidParameterException(invalidParameterExceptionValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(ListGroundStationReservationsError)} holds no value.")
        };

    public void Match(Action<DependencyException> onDependencyException,
        Action<InvalidParameterException> onInvalidParameterException,
        Action<RawError> otherwise)
    {
        if (TryGetDependencyException(out var dependencyExceptionValue)) onDependencyException(
            dependencyExceptionValue);
        else if (TryGetInvalidParameterException(out var invalidParameterExceptionValue)) onInvalidParameterException(
            invalidParameterExceptionValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(ListGroundStationReservationsError)} holds no value.");
    }

    private static Task<ListGroundStationReservationsError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            431 => response.Json<InvalidParameterException>().As(AsInvalidParameterException),
            531 => response.Json<DependencyException>().As(AsDependencyException),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<ListGroundStationReservationsError> Response { get; } = new(Create);
}
