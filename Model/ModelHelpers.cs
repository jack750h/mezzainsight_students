using System.Linq;

namespace Model
{
    public static class ModelHelpers
    {
        public static void ReplaceNullStringsWithEmpty(object model)
        {
            var stringProperties = model.GetType()
                                        .GetProperties()
                                        .Where(p => p.PropertyType == typeof(string));

            foreach (var prop in stringProperties)
            {
                var val = (string)prop.GetValue(model);

                if (val == null)
                {
                    //if (prop.Name == "CustNote")
                    //    prop.SetValue(model, "No Notes");
                    //else
                        prop.SetValue(model, "");
                }
            }
        }
    }
}
