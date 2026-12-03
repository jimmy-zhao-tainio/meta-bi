using System.Security.Cryptography;
using System.Text;
using Meta.Operations.Domain;

namespace MetaTransform.Binding;

/// <summary>Identifies the modeled input read by Binding across workspace representations.</summary>
public static class BindingInputSnapshot
{
    public static string Fingerprint(InMemoryWorkspace state)
    {
        using var sha = SHA256.Create();
        using var stream = new CryptoStream(Stream.Null, sha, CryptoStreamMode.Write);
        using var buffer = new BufferedStream(stream);
        using var writer = new BinaryWriter(buffer, Encoding.UTF8, leaveOpen: true);
        writer.Write(state.Model.ComputeContractSignature());
        foreach (var entity in state.Instance.RecordsByEntity.Where(e => e.Value.Count > 0).OrderBy(e => e.Key, StringComparer.Ordinal))
        {
            writer.Write(entity.Key);
            writer.Write(entity.Value.Count);
            foreach (var record in entity.Value.OrderBy(row => row.Id, StringComparer.Ordinal))
            {
                writer.Write(record.Id);
                WriteMembers(record.Values);
                WriteMembers(record.RelationshipIds);
            }
        }
        writer.Flush();
        stream.FlushFinalBlock();
        return Convert.ToHexString(sha.Hash!);

        void WriteMembers(Dictionary<string, string> members)
        {
            writer.Write(members.Count);
            foreach (var (name, value) in members.OrderBy(pair => pair.Key, StringComparer.Ordinal))
            {
                writer.Write(name);
                writer.Write(value);
            }
        }
    }
}
