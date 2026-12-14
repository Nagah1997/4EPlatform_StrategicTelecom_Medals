

namespace _4EPlatform.Application.Helpers
{
    public class MetadataValueModelBinder : IModelBinder
    {
        public Task BindModelAsync(ModelBindingContext bindingContext)
        {
            if (bindingContext == null)
                throw new ArgumentNullException(nameof(bindingContext));

            var values = bindingContext.ValueProvider.GetValue(bindingContext.ModelName);

            if (values.Length == 0)
                return Task.CompletedTask;
            var options = new JsonSerializerOptions() { PropertyNameCaseInsensitive = true };

            var desterilized = JsonSerializer.Deserialize(values.FirstValue ?? " ", bindingContext.ModelType, options);

            bindingContext.Result = ModelBindingResult.Success(desterilized);
            return Task.CompletedTask;
        }
    }
}
