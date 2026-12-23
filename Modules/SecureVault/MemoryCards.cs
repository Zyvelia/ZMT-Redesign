using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;

namespace ZSecureVault;

// There is intentionally no account, URL, username, or service mapping.
internal static class MemoryCards
{
    public static VaultEntry Create(Guid id, string alias, string answer)
    {
        alias = alias.Trim();
        if (alias.Length is < 1 or > 120)
            throw new ArgumentException("Use a private alias of 1–120 characters.");
        if (answer.Length is < 1 or > 2048)
            throw new ArgumentException("Enter an answer of 1–2048 characters.");
        return new VaultEntry(id, alias, "", answer, "", "", "", "", false);
    }
}

// In-memory session only. An incorrect answer never advances the card.
internal sealed class MemoryPractice
{
    private readonly VaultEntry[] cards;
    private int index;
    public MemoryPractice(IEnumerable<VaultEntry> source)
    {
        cards = source.ToArray();
        for (int i = cards.Length - 1; i > 0; i--)
        {
            int j = RandomNumberGenerator.GetInt32(i + 1);
            (cards[i], cards[j]) = (cards[j], cards[i]);
        }
    }
    public int Total => cards.Length;
    public int Completed => index;
    public int Attempts { get; private set; }
    public string? Prompt => index < cards.Length ? cards[index].Title : null;
    public bool TryAnswer(string answer)
    {
        if (index >= cards.Length || answer.Length == 0) return false;
        Attempts++;
        if (!string.Equals(answer, cards[index].Password, StringComparison.Ordinal)) return false;
        index++;
        return true;
    }
}
