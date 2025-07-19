using System;
using System.Text.Json;
using Prise.Proxy;

namespace Prise.Infrastructure {
    public class JsonSerializerResultConverter : ResultConverter {
        public override object Deserialize(Type localType, Type remoteType, object value) {
            // Get the local type
            var resultType = localType;
            // Check if the type is a Task<T>
            if (localType.BaseType == typeof(System.Threading.Tasks.Task)) {
                // Get the <T>
                resultType = localType.GenericTypeArguments[0];
            }

            if (value != null && value.GetType().Name == nameof(JsonElement)) {
                return JsonSerializer.Deserialize(value.ToString(), resultType);

            }

            // First, serialize the object into a string
            // Second, deserialize it using the correct type
            return JsonSerializer.Deserialize(JsonSerializer.Serialize(value), resultType);
        }
    }
}