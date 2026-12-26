#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace Cartesia
{
    /// <summary>
    /// See valid values from [GET /accents](/api-reference/accents/list) where `is_localizable` is `true`
    /// </summary>
    public readonly partial struct AttachVoiceAccent : global::System.IEquatable<AttachVoiceAccent>
    {
        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Cartesia.AttachVoiceAccentEnum? Enum { get; init; }
#else
        public global::Cartesia.AttachVoiceAccentEnum? Enum { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Enum))]
#endif
        public bool IsEnum => Enum != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickEnum(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Cartesia.AttachVoiceAccentEnum? value)
        {
            value = Enum;
            return IsEnum;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Cartesia.AttachVoiceAccentEnum PickEnum() => Enum is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Enum' but the value was {ToString()}.");

        /// <summary>
        /// A valid accent that is not listed above, such as one added recently.
        /// </summary>
#if NET6_0_OR_GREATER
        public string? Other { get; init; }
#else
        public string? Other { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Other))]
#endif
        public bool IsOther => Other != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickOther(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out string? value)
        {
            value = Other;
            return IsOther;
        }

        /// <summary>
        ///
        /// </summary>
        public string PickOther() => Other is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Other' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator AttachVoiceAccent(global::Cartesia.AttachVoiceAccentEnum value) => new AttachVoiceAccent((global::Cartesia.AttachVoiceAccentEnum?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Cartesia.AttachVoiceAccentEnum?(AttachVoiceAccent @this) => @this.Enum;

        /// <summary>
        ///
        /// </summary>
        public AttachVoiceAccent(global::Cartesia.AttachVoiceAccentEnum? value)
        {
            Enum = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static AttachVoiceAccent FromEnum(global::Cartesia.AttachVoiceAccentEnum? value) => new AttachVoiceAccent(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator AttachVoiceAccent(string value) => new AttachVoiceAccent((string?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator string?(AttachVoiceAccent @this) => @this.Other;

        /// <summary>
        ///
        /// </summary>
        public AttachVoiceAccent(string? value)
        {
            Other = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static AttachVoiceAccent FromOther(string? value) => new AttachVoiceAccent(value);

        /// <summary>
        ///
        /// </summary>
        public AttachVoiceAccent(
            global::Cartesia.AttachVoiceAccentEnum? @enum,
            string? other
            )
        {
            Enum = @enum;
            Other = other;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            Other as object ??
            Enum as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            Enum?.ToValueString() ??
            Other?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsEnum || IsOther;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::Cartesia.AttachVoiceAccentEnum?, TResult>? @enum = null,
            global::System.Func<string, TResult>? other = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Enum is { } __value0 && @enum != null)
            {
                return @enum(__value0);
            }
            else if (Other is { } __value1 && other != null)
            {
                return other(__value1);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::Cartesia.AttachVoiceAccentEnum?>? @enum = null,

            global::System.Action<string>? other = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Enum is { } __value0)
            {
                @enum?.Invoke(__value0);
            }
            else if (Other is { } __value1)
            {
                other?.Invoke(__value1);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::Cartesia.AttachVoiceAccentEnum?>? @enum = null,
            global::System.Action<string>? other = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Enum is { } __value0)
            {
                @enum?.Invoke(__value0);
            }
            else if (Other is { } __value1)
            {
                other?.Invoke(__value1);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public override int GetHashCode()
        {
            var fields = new object?[]
            {
                Enum,
                typeof(global::Cartesia.AttachVoiceAccentEnum),
                Other,
                typeof(string),
            };
            const int offset = unchecked((int)2166136261);
            const int prime = 16777619;
            static int HashCodeAggregator(int hashCode, object? value) => value == null
                ? (hashCode ^ 0) * prime
                : (hashCode ^ value.GetHashCode()) * prime;

            return global::System.Linq.Enumerable.Aggregate(fields, offset, HashCodeAggregator);
        }

        /// <summary>
        ///
        /// </summary>
        public bool Equals(AttachVoiceAccent other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::Cartesia.AttachVoiceAccentEnum?>.Default.Equals(Enum, other.Enum) &&
                global::System.Collections.Generic.EqualityComparer<string?>.Default.Equals(Other, other.Other)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(AttachVoiceAccent obj1, AttachVoiceAccent obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<AttachVoiceAccent>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(AttachVoiceAccent obj1, AttachVoiceAccent obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is AttachVoiceAccent o && Equals(o);
        }
    }
}
