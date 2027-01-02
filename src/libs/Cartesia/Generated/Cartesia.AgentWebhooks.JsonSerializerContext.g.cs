
#nullable enable

namespace Cartesia
{
    /// <summary>
    ///
    /// </summary>
    [global::System.Text.Json.Serialization.JsonSourceGenerationOptions(
        DefaultIgnoreCondition = global::System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull
    )]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.Dictionary<string, string>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.Dictionary<string, object>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<object>), TypeInfoPropertyName = "SystemCollectionsGeneric_ObjectList")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(string[]))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Text.Json.JsonElement?))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(bool))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.DateTime))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(string))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(int))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Cartesia.PublicErrorResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Cartesia.CreateManagedWebhookV1Request))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Cartesia.ManagedWebhookWithSecretV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Cartesia.ManagedWebhookAgentV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Cartesia.ManagedWebhookAgentV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Cartesia.ManagedWebhookAgentV1Field>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Cartesia.ManagedWebhookAgentV1Field), TypeInfoPropertyName = "ManagedWebhookAgentV1Field2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Cartesia.ListManagedWebhooksV1Response))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Cartesia.ManagedWebhookV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Cartesia.ManagedWebhookV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Cartesia.UpdateManagedWebhookV1Request))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Cartesia.PostV1AgentsWebhooksCartesiaVersion), TypeInfoPropertyName = "PostV1AgentsWebhooksCartesiaVersion2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Cartesia.GetV1AgentsWebhooksCartesiaVersion), TypeInfoPropertyName = "GetV1AgentsWebhooksCartesiaVersion2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Cartesia.GetV1AgentsWebhooksByWebhookIdCartesiaVersion), TypeInfoPropertyName = "GetV1AgentsWebhooksByWebhookIdCartesiaVersion2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Cartesia.PatchV1AgentsWebhooksByWebhookIdCartesiaVersion), TypeInfoPropertyName = "PatchV1AgentsWebhooksByWebhookIdCartesiaVersion2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Cartesia.DeleteV1AgentsWebhooksByWebhookIdCartesiaVersion), TypeInfoPropertyName = "DeleteV1AgentsWebhooksByWebhookIdCartesiaVersion2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(bool?))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.DateTime?))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(int?))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Cartesia.ManagedWebhookAgentV1Field?), TypeInfoPropertyName = "NullableManagedWebhookAgentV1Field2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Cartesia.PostV1AgentsWebhooksCartesiaVersion?), TypeInfoPropertyName = "NullablePostV1AgentsWebhooksCartesiaVersion2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Cartesia.GetV1AgentsWebhooksCartesiaVersion?), TypeInfoPropertyName = "NullableGetV1AgentsWebhooksCartesiaVersion2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Cartesia.GetV1AgentsWebhooksByWebhookIdCartesiaVersion?), TypeInfoPropertyName = "NullableGetV1AgentsWebhooksByWebhookIdCartesiaVersion2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Cartesia.PatchV1AgentsWebhooksByWebhookIdCartesiaVersion?), TypeInfoPropertyName = "NullablePatchV1AgentsWebhooksByWebhookIdCartesiaVersion2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Cartesia.DeleteV1AgentsWebhooksByWebhookIdCartesiaVersion?), TypeInfoPropertyName = "NullableDeleteV1AgentsWebhooksByWebhookIdCartesiaVersion2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Cartesia.ManagedWebhookAgentV1>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Cartesia.ManagedWebhookAgentV1Field>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Cartesia.ManagedWebhookV1>))]
    internal sealed partial class AgentWebhooksSourceGenerationContextChunk0 : global::System.Text.Json.Serialization.JsonSerializerContext
    {
    }
    /// <summary>
    ///
    /// </summary>
    public sealed partial class AgentWebhooksSourceGenerationContext : global::System.Text.Json.Serialization.JsonSerializerContext
    {
        private static readonly global::System.Text.Json.Serialization.Metadata.IJsonTypeInfoResolver Resolver = new LazyChunkResolver();

        [global::System.ComponentModel.EditorBrowsable(global::System.ComponentModel.EditorBrowsableState.Never)]
        internal static global::System.Text.Json.Serialization.Metadata.IJsonTypeInfoResolver TypeInfoResolver => Resolver;


        private static readonly global::System.Text.Json.JsonSerializerOptions DefaultOptions = CreateDefaultOptions();

        /// <summary>
        ///
        /// </summary>
        public static AgentWebhooksSourceGenerationContext Default { get; } = new(DefaultOptions);

        private AgentWebhooksSourceGenerationContext(global::System.Text.Json.JsonSerializerOptions options)
            : base(options)
        {
        }

        /// <inheritdoc />
        protected override global::System.Text.Json.JsonSerializerOptions? GeneratedSerializerOptions => DefaultOptions;

        /// <inheritdoc />
        public override global::System.Text.Json.Serialization.Metadata.JsonTypeInfo? GetTypeInfo(global::System.Type type)
        {
            return Resolver.GetTypeInfo(type, Options);
        }

        /// <summary>
        /// Adds this package's converters to <paramref name="options"/>.
        /// </summary>
        /// <remarks>
        /// A converter has to be on the options a chained resolver builds its JsonTypeInfo against,
        /// and a context resolves types from every package below it. Each package contributes only
        /// what it owns and calls down the chain for the rest, so the family's converter table is
        /// written once rather than copied into all of them.
        /// </remarks>
        [global::System.ComponentModel.EditorBrowsable(global::System.ComponentModel.EditorBrowsableState.Never)]
        public static void AddConverters(global::System.Text.Json.JsonSerializerOptions options)
        {
            options.Converters.Add(new global::Cartesia.JsonConverters.AnyOfJsonConverter<string, double?, bool?>());
            options.Converters.Add(new global::Cartesia.JsonConverters.AnyOfJsonConverter<string, double?, bool?>());
            options.Converters.Add(new global::Cartesia.JsonConverters.AnyOfJsonConverter<string, double?, bool?>());
            options.Converters.Add(new global::Cartesia.JsonConverters.AnyOfJsonConverter<string, double?, bool?>());
            options.Converters.Add(new global::Cartesia.JsonConverters.AnyOfJsonConverter<string, double?, bool?>());
            options.Converters.Add(new global::Cartesia.JsonConverters.AnyOfJsonConverter<string, double?, bool?>());
            options.Converters.Add(new global::Cartesia.JsonConverters.AnyOfJsonConverter<string, double?, bool?>());
            options.Converters.Add(new global::Cartesia.JsonConverters.AnyOfJsonConverter<string, double?, bool?>());
            options.Converters.Add(new global::Cartesia.JsonConverters.AnyOfJsonConverter<string, double?, bool?>());
            options.Converters.Add(new global::Cartesia.JsonConverters.AnyOfJsonConverter<string, double?, bool?>());
            options.Converters.Add(new global::Cartesia.JsonConverters.AnyOfJsonConverter<string, double?, bool?>());
            options.Converters.Add(new global::Cartesia.JsonConverters.OneOfJsonConverter<string, double?, bool?>());
            options.Converters.Add(new global::Cartesia.JsonConverters.UnixTimestampJsonConverter());
            options.Converters.Add(new LazyEnumJsonConverterFactory());
        }

        private static global::System.Text.Json.JsonSerializerOptions CreateDefaultOptions()
        {
            var options = new global::System.Text.Json.JsonSerializerOptions
            {
                DefaultIgnoreCondition = global::System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull,
                TypeInfoResolver = Resolver,
            };
            AddConverters(options);

            return options;
        }


        private sealed class LazyEnumJsonConverterFactory : global::System.Text.Json.Serialization.JsonConverterFactory
        {
            public override bool CanConvert(global::System.Type typeToConvert)
            {
                return
                    typeToConvert == typeof(global::Cartesia.ManagedWebhookAgentV1Field)

                    || typeToConvert == typeof(global::Cartesia.ManagedWebhookAgentV1Field?)

                    || typeToConvert == typeof(global::Cartesia.PostV1AgentsWebhooksCartesiaVersion)

                    || typeToConvert == typeof(global::Cartesia.PostV1AgentsWebhooksCartesiaVersion?)

                    || typeToConvert == typeof(global::Cartesia.GetV1AgentsWebhooksCartesiaVersion)

                    || typeToConvert == typeof(global::Cartesia.GetV1AgentsWebhooksCartesiaVersion?)

                    || typeToConvert == typeof(global::Cartesia.GetV1AgentsWebhooksByWebhookIdCartesiaVersion)

                    || typeToConvert == typeof(global::Cartesia.GetV1AgentsWebhooksByWebhookIdCartesiaVersion?)

                    || typeToConvert == typeof(global::Cartesia.PatchV1AgentsWebhooksByWebhookIdCartesiaVersion)

                    || typeToConvert == typeof(global::Cartesia.PatchV1AgentsWebhooksByWebhookIdCartesiaVersion?)

                    || typeToConvert == typeof(global::Cartesia.DeleteV1AgentsWebhooksByWebhookIdCartesiaVersion)

                    || typeToConvert == typeof(global::Cartesia.DeleteV1AgentsWebhooksByWebhookIdCartesiaVersion?);
            }

            public override global::System.Text.Json.Serialization.JsonConverter CreateConverter(
                global::System.Type typeToConvert,
                global::System.Text.Json.JsonSerializerOptions options)
            {
                if (typeToConvert == typeof(global::Cartesia.ManagedWebhookAgentV1Field))
                {
                    return new global::Cartesia.JsonConverters.ManagedWebhookAgentV1FieldJsonConverter();
                }

                if (typeToConvert == typeof(global::Cartesia.ManagedWebhookAgentV1Field?))
                {
                    return new global::Cartesia.JsonConverters.ManagedWebhookAgentV1FieldNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Cartesia.PostV1AgentsWebhooksCartesiaVersion))
                {
                    return new global::Cartesia.JsonConverters.PostV1AgentsWebhooksCartesiaVersionJsonConverter();
                }

                if (typeToConvert == typeof(global::Cartesia.PostV1AgentsWebhooksCartesiaVersion?))
                {
                    return new global::Cartesia.JsonConverters.PostV1AgentsWebhooksCartesiaVersionNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Cartesia.GetV1AgentsWebhooksCartesiaVersion))
                {
                    return new global::Cartesia.JsonConverters.GetV1AgentsWebhooksCartesiaVersionJsonConverter();
                }

                if (typeToConvert == typeof(global::Cartesia.GetV1AgentsWebhooksCartesiaVersion?))
                {
                    return new global::Cartesia.JsonConverters.GetV1AgentsWebhooksCartesiaVersionNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Cartesia.GetV1AgentsWebhooksByWebhookIdCartesiaVersion))
                {
                    return new global::Cartesia.JsonConverters.GetV1AgentsWebhooksByWebhookIdCartesiaVersionJsonConverter();
                }

                if (typeToConvert == typeof(global::Cartesia.GetV1AgentsWebhooksByWebhookIdCartesiaVersion?))
                {
                    return new global::Cartesia.JsonConverters.GetV1AgentsWebhooksByWebhookIdCartesiaVersionNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Cartesia.PatchV1AgentsWebhooksByWebhookIdCartesiaVersion))
                {
                    return new global::Cartesia.JsonConverters.PatchV1AgentsWebhooksByWebhookIdCartesiaVersionJsonConverter();
                }

                if (typeToConvert == typeof(global::Cartesia.PatchV1AgentsWebhooksByWebhookIdCartesiaVersion?))
                {
                    return new global::Cartesia.JsonConverters.PatchV1AgentsWebhooksByWebhookIdCartesiaVersionNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Cartesia.DeleteV1AgentsWebhooksByWebhookIdCartesiaVersion))
                {
                    return new global::Cartesia.JsonConverters.DeleteV1AgentsWebhooksByWebhookIdCartesiaVersionJsonConverter();
                }

                if (typeToConvert == typeof(global::Cartesia.DeleteV1AgentsWebhooksByWebhookIdCartesiaVersion?))
                {
                    return new global::Cartesia.JsonConverters.DeleteV1AgentsWebhooksByWebhookIdCartesiaVersionNullableJsonConverter();
                }
                throw new global::System.NotSupportedException($"No generated enum converter is registered for '{typeToConvert}'.");
            }
        }

        private sealed class LazyChunkResolver : global::System.Text.Json.Serialization.Metadata.IJsonTypeInfoResolver
        {
            private readonly object _gate = new();
            private readonly global::System.Text.Json.Serialization.Metadata.IJsonTypeInfoResolver?[] _resolvers = new global::System.Text.Json.Serialization.Metadata.IJsonTypeInfoResolver?[1];

            public global::System.Text.Json.Serialization.Metadata.JsonTypeInfo? GetTypeInfo(
                global::System.Type type,
                global::System.Text.Json.JsonSerializerOptions options)
            {
                for (var index = 0; index < _resolvers.Length; index++)
                {
                    var typeInfo = GetResolver(index).GetTypeInfo(type, options);
                    if (typeInfo is not null)
                    {
                        return typeInfo;
                    }
                }

                return null;
            }

            private global::System.Text.Json.Serialization.Metadata.IJsonTypeInfoResolver GetResolver(int index)
            {
                var resolver = global::System.Threading.Volatile.Read(ref _resolvers[index]);
                if (resolver is not null)
                {
                    return resolver;
                }

                lock (_gate)
                {
                    return _resolvers[index] ??= CreateResolver(index);
                }
            }

            private static global::System.Text.Json.Serialization.Metadata.IJsonTypeInfoResolver CreateResolver(int index)
            {
                return index switch
                {
                    0 => new AgentWebhooksSourceGenerationContextChunk0(new global::System.Text.Json.JsonSerializerOptions()),
                    _ => throw new global::System.ArgumentOutOfRangeException(nameof(index)),
                };
            }
        }
    }
}