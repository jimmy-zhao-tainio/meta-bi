namespace MetaTransform.Binding;

/// <summary>Identities recorded on validation links into the combined source schema.</summary>
public static class BindingSourceIdentity
{
    public static string SchemaObject(string system, string id) => $"source:{system}:schema-object:{id}";
    public static string Field(string system, string id) => $"source:{system}:field:{id}";
}
