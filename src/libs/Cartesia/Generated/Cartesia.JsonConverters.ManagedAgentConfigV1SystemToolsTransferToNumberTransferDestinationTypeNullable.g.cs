#nullable enable

namespace Cartesia.JsonConverters
{
    /// <inheritdoc />
    public sealed class ManagedAgentConfigV1SystemToolsTransferToNumberTransferDestinationTypeNullableJsonConverter : global::System.Text.Json.Serialization.JsonConverter<global::Cartesia.ManagedAgentConfigV1SystemToolsTransferToNumberTransferDestinationType?>
    {
        /// <inheritdoc />
        public override global::Cartesia.ManagedAgentConfigV1SystemToolsTransferToNumberTransferDestinationType? Read(
            ref global::System.Text.Json.Utf8JsonReader reader,
            global::System.Type typeToConvert,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            switch (reader.TokenType)
            {
                case global::System.Text.Json.JsonTokenType.String:
                {
                    var stringValue = reader.GetString();
                    if (stringValue != null)
                    {
                        return global::Cartesia.ManagedAgentConfigV1SystemToolsTransferToNumberTransferDestinationTypeExtensions.ToEnum(stringValue);
                    }

                    break;
                }
                case global::System.Text.Json.JsonTokenType.Number:
                {
                    var numValue = reader.GetInt32();
                    return (global::Cartesia.ManagedAgentConfigV1SystemToolsTransferToNumberTransferDestinationType)numValue;
                }
                case global::System.Text.Json.JsonTokenType.Null:
                {
                    return default(global::Cartesia.ManagedAgentConfigV1SystemToolsTransferToNumberTransferDestinationType?);
                }
                default:
                    throw new global::System.ArgumentOutOfRangeException(nameof(reader));
            }

            return default;
        }

        /// <inheritdoc />
        public override void Write(
            global::System.Text.Json.Utf8JsonWriter writer,
            global::Cartesia.ManagedAgentConfigV1SystemToolsTransferToNumberTransferDestinationType? value,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            writer = writer ?? throw new global::System.ArgumentNullException(nameof(writer));

            if (value == null)
            {
                writer.WriteNullValue();
            }
            else
            {
                writer.WriteStringValue(global::Cartesia.ManagedAgentConfigV1SystemToolsTransferToNumberTransferDestinationTypeExtensions.ToValueString(value.Value));
            }
        }
    }
}
