# Password Memory Trainer (Secure Vault 2.2.0)

Open Secure Vault, unlock it, show private information if privacy mode is enabled, then choose **Memory trainer**. Create a separate master passphrase. This is a second encrypted local vault, not a second copy of your regular credential library.

- Add unrelated aliases and their exact passwords. Do not enter service names, email addresses, URLs, or identifying hints. Memorize the alias-to-account association yourself.
- Use **Study / edit** to reveal a card's answer deliberately for up to ten seconds, or replace it.
- **Start practice** shuffles the cards. An incorrect answer stays on the current card; an exact, case-sensitive answer advances. Session counts are not persisted and attempted guesses are not logged or sent to services.
- Back or Lock trainer clears the page, passwords and deck session. Leaving the module, minimizing or deactivating the host locks both vaults while the trainer is open, regardless of regular vault navigation preferences. The normal idle lock also applies.
- Create an encrypted backup from the deck. It is saved under the module data directory in `memory-backups`; copy it to another trusted device while the app is closed.
- The active deck is `%LOCALAPPDATA%\ZMultiTool\module-data\secure-vault\memory-deck.zvault`. With ZMT fully closed, keep a copy of the current deck before restoring an older encrypted backup to this filename. Unlock restored decks using the original trainer passphrase.

The trainer reuses the existing VaultStore AES-256-GCM format and PBKDF2-SHA256 (600,000 iterations) with independent random salt and key. It never persists attempted guesses, account mappings, or session statistics. It does not import existing credentials automatically. A separate file does not hide its existence from local filesystem inspection; the alias scheme is privacy separation, not a substitute for strong passwords or 2FA. Malware, keyloggers, screen capture and memory inspection on an unlocked device remain risks. Never test real passwords in a development build until the build and security behavior have been reviewed. A forgotten trainer passphrase cannot be recovered by ZMT.

## Verification

Run `dotnet run --project tests/VaultCoreTests/VaultCoreTests.csproj` and build `Modules/SecureVault/ZSecureVault.csproj` on Windows with .NET 8. Test wrong trainer password, random card order, wrong answer retry, exact answer advance, ten-second study masking, encrypted backup, and lock on focus loss, navigation, idle and minimize. Verify ordinary vault data and backups remain unchanged.
