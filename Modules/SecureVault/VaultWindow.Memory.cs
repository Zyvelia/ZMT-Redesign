using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using ZModuleSdk;

namespace ZSecureVault;

internal sealed partial class VaultWindow
{
    private bool memoryScreen;
    private VaultStore? memoryStore;
    private VaultAuthentication? memoryAuthentication;
    private Task<string?>? memoryAuthenticationWorker;
    private MemoryPractice? memoryPractice;
    private readonly List<PasswordBox> memorySecrets = new();
    private readonly List<TextBox> memoryFields = new();
    private readonly System.Diagnostics.Stopwatch memoryRevealAge = new();
    private TextBlock? memoryReveal;
    private string MemoryPath => Path.Combine(Path.GetDirectoryName(vaultPath)!, "memory-deck.zvault");

    private bool MemoryAvailable => memoryScreen && !closing && IsVisible && store.Unlocked &&
        !privacyHidden && attachedWindow?.WindowState != WindowState.Minimized;
    private bool MemoryUnlocked => MemoryAvailable && memoryStore?.Unlocked == true;

    private void HideMemoryAnswer()
    {
        if (memoryReveal != null) memoryReveal.Text = PrivacyMask;
        memoryReveal = null;
        memoryRevealAge.Reset();
    }

    private void ClearMemoryFields()
    {
        HideMemoryAnswer();
        foreach (var secret in memorySecrets) secret.Clear();
        foreach (var field in memoryFields) field.Clear();
        memorySecrets.Clear();
        memoryFields.Clear();
    }

    private void CloseMemorySecrets()
    {
        ClearMemoryFields();
        memoryPractice = null;
        memoryAuthentication?.Dispose();
        memoryStore?.Dispose();
        memoryStore = null;
    }

    // Called by the existing vault reset, lock and dispose paths.
    private void ClearMemoryTrainer()
    {
        CloseMemorySecrets();
        memoryScreen = false;
    }

    private void ShowMemoryTrainer()
    {
        if (closing || !store.Unlocked || editing) return;
        if (privacyHidden) { if (status != null) status.Text = "Show private information before opening the trainer."; return; }
        HidePassword();
        ClearClipboard();
        Reset();
        memoryScreen = true;
        ShowMemoryUnlock();
    }

    private StackPanel MemoryPage(string title)
    {
        ClearMemoryFields();
        shell.Children.Clear();
        var root = Stack();
        root.MaxWidth = 760;
        root.Margin = new Thickness(16);
        var nav = Row();
        Add(nav, Action("Back to Secure Vault", () => { if (MemoryAvailable) ShowLibrary(); }));
        if (memoryStore?.Unlocked == true)
            Add(nav, Action("Lock trainer", () => { if (MemoryAvailable) { CloseMemorySecrets(); ShowMemoryUnlock(); } }));
        Add(root, nav, Text(title, 25, Ink, true));
        shell.Children.Add(new ScrollViewer
        {
            Content = root,
            HorizontalContentAlignment = HorizontalAlignment.Stretch,
            VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
            HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled
        });
        return root;
    }

    private PasswordBox MemorySecret(string label, StackPanel panel)
    {
        var field = Secret();
        field.MaxLength = 2048;
        field.MinHeight = 40;
        memorySecrets.Add(field);
        LabelField(panel, label, field);
        return field;
    }

    private void ShowMemoryUnlock(string? message = null)
    {
        if (!MemoryAvailable) return;
        memoryPractice = null;
        var root = MemoryPage("Password Memory Trainer");
        bool create = !File.Exists(MemoryPath);
        var panel = Stack();
        Add(panel, Text(create ? "Create your private flashcard deck" : "Unlock your private flashcards", 19, Ink, true),
            Text("Separate local encryption. Only aliases and answers are stored; never enter the actual service name as an alias.", 13, Muted));
        var password = MemorySecret(create ? "New trainer master password (12+ characters)" : "Trainer master password", panel);
        var confirmPassword = create ? MemorySecret("Confirm trainer master password", panel) : null;
        var feedback = Text(message ?? "", 13, Accent);
        bool pending = memoryAuthenticationWorker is { IsCompleted: false };
        Button? submit = null;
        async void Verify()
        {
            if (!MemoryAvailable || memoryStore != null || memoryAuthenticationWorker is { IsCompleted: false }) return;
            string input = password.Password;
            if (input.Length == 0 || (create && (input.Length < 12 || input != confirmPassword?.Password)))
            {
                feedback.Text = create ? "Use a matching master passphrase of at least 12 characters." : "Enter the trainer master password.";
                return;
            }
            password.Clear();
            confirmPassword?.Clear();
            if (submit != null) submit.IsEnabled = false;
            password.IsEnabled = false;
            if (confirmPassword != null) confirmPassword.IsEnabled = false;
            feedback.Text = create ? "Creating encrypted deck…" : "Unlocking encrypted deck…";
            var attempt = new VaultAuthentication();
            memoryAuthentication = attempt;
            var worker = Task.Run(() => attempt.Run(MemoryPath, input, create));
            memoryAuthenticationWorker = worker;
            try
            {
                string? error = await worker;
                input = "";
                if (attempt.Cancelled || !MemoryAvailable || !ReferenceEquals(memoryAuthentication, attempt)) return;
                if (error != null) { ShowMemoryUnlock(error); return; }
                var accepted = attempt.Take();
                if (accepted == null) { ShowMemoryUnlock("Unable to unlock the deck."); return; }
                memoryStore = accepted;
                Touch();
                ShowMemoryHome();
            }
            catch
            {
                if (MemoryAvailable && ReferenceEquals(memoryAuthentication, attempt))
                {
                    memoryStore?.Dispose();
                    memoryStore = null;
                    ShowMemoryUnlock("Unable to open the encrypted deck.");
                }
            }
            finally
            {
                attempt.Dispose();
                if (ReferenceEquals(memoryAuthentication, attempt))
                {
                    memoryAuthentication = null;
                    memoryAuthenticationWorker = null;
                    // A cancelled page is never resurrected by a completed worker.
                }
            }
        }
        submit = Action(create ? "Create encrypted deck" : "Unlock deck", Verify);
        ModuleDesign.Use(submit, ModuleDesign.PrimaryStyle);
        submit.IsEnabled = !pending;
        submit.IsDefault = !pending;
        if (pending) feedback.Text = "Previous verification is finishing. Reopen the trainer to retry.";
        Add(panel, feedback, submit,
            Text("Use a different, strong master passphrase from your main vault. There is no password recovery.", 12, Muted));
        root.Children.Add(Panel(panel));
        password.Focus();
    }

    private void ShowMemoryHome(string? message = null)
    {
        if (!MemoryUnlocked) return;
        memoryPractice = null;
        var root = MemoryPage("Password Memory Trainer");
        var entries = memoryStore!.Entries.OrderBy(x => x.Title, StringComparer.OrdinalIgnoreCase).ToList();
        var bar = Row();
        var start = Action("Start practice", () =>
        {
            if (!MemoryUnlocked || memoryStore!.Entries.Count == 0) return;
            memoryPractice = new MemoryPractice(memoryStore.Entries);
            ShowMemoryQuestion();
        });
        start.IsEnabled = entries.Count > 0;
        ModuleDesign.Use(start, ModuleDesign.PrimaryStyle);
        Add(bar, start, Action("+ New flashcard", () => EditMemoryCard(null)),
            Action("Encrypted backup", BackupMemoryDeck));
        Add(root, Text(entries.Count + " private flashcards", 15, Muted), bar);
        if (!string.IsNullOrEmpty(message)) Add(root, Text(message, 13, Accent));
        Add(root, Text("Use unrelated code names and remember which service each represents. The deck contains no account mapping.", 13, Muted));
        if (entries.Count == 0) Add(root, Text("Create a card, then practice typing its answer until you get it right.", 15, Ink));
        foreach (var entry in entries)
        {
            var panel = Stack();
            Add(panel, Text(entry.Title, 17, Ink, true));
            var row = Row();
            Add(row, Action("Study / edit", () => EditMemoryCard(entry.Id)));
            panel.Children.Add(row);
            root.Children.Add(Panel(panel));
        }
    }

    private void EditMemoryCard(Guid? id)
    {
        if (!MemoryUnlocked) return;
        var existing = id.HasValue ? memoryStore!.Entries.FirstOrDefault(x => x.Id == id.Value) : null;
        if (id.HasValue && existing == null) return;
        var root = MemoryPage(existing == null ? "New private flashcard" : "Study / edit flashcard");
        var section = Stack();
        var alias = Field(existing?.Title ?? "");
        alias.MaxLength = 120;
        memoryFields.Add(alias);
        LabelField(section, "Private alias (not a service name)", alias);
        var answer = MemorySecret(existing == null ? "Password to remember" : "Replacement password (leave empty to keep)", section);
        if (existing != null)
        {
            var hidden = Text(PrivacyMask, 18, Ink);
            Add(section, Text("Current answer", 12, Muted), hidden,
                Action("Reveal current answer (10s)", () =>
                {
                    if (!MemoryUnlocked) return;
                    HideMemoryAnswer();
                    memoryReveal = hidden;
                    hidden.Text = existing.Password;
                    memoryRevealAge.Restart();
                }));
        }
        var feedback = Text("", 13, Accent);
        var save = Action("Save flashcard", () =>
        {
            if (!MemoryUnlocked) return;
            try
            {
                var card = MemoryCards.Create(existing?.Id ?? Guid.NewGuid(), alias.Text,
                    answer.Password.Length == 0 && existing != null ? existing.Password : answer.Password);
                if (memoryStore!.Entries.Any(x => x.Id != card.Id && string.Equals(x.Title, card.Title, StringComparison.OrdinalIgnoreCase)))
                {
                    feedback.Text = "Choose an alias not already in this deck.";
                    return;
                }
                memoryStore.Save(memoryStore.Entries.Where(x => x.Id != card.Id).Append(card));
                ShowMemoryHome("Flashcard saved.");
            }
            catch (ArgumentException ex) { feedback.Text = ex.Message; }
            catch { feedback.Text = "Save failed. The existing encrypted deck was not replaced."; }
        });
        ModuleDesign.Use(save, ModuleDesign.PrimaryStyle);
        var actions = Row();
        Add(actions, save, Action("Cancel", () => ShowMemoryHome()));
        if (existing != null)
        {
            bool armed = false;
            var delete = Action("Delete card", () =>
            {
                if (!MemoryUnlocked) return;
                if (!armed) { armed = true; feedback.Text = "Press Delete card again to confirm."; return; }
                try
                {
                    memoryStore!.Save(memoryStore.Entries.Where(x => x.Id != existing.Id));
                    ShowMemoryHome("Flashcard deleted.");
                }
                catch { feedback.Text = "Delete failed; the encrypted deck was retained."; }
            });
            Add(actions, delete);
        }
        Add(section, feedback, actions);
        root.Children.Add(Panel(section));
    }

    private void ShowMemoryQuestion()
    {
        if (!MemoryUnlocked || memoryPractice == null) return;
        var session = memoryPractice;
        if (session.Prompt == null)
        {
            var done = MemoryPage("Practice complete");
            Add(done, Text($"You recalled all {session.Total} passwords in {session.Attempts} attempts.", 19, Ink, true),
                Action("Back to deck", () => ShowMemoryHome()));
            memoryPractice = null;
            return;
        }
        var root = MemoryPage("Recall the password");
        var card = Stack();
        Add(card, Text($"Card {session.Completed + 1} of {session.Total}", 13, Muted),
            Text(session.Prompt, 29, Ink, true));
        var progress = new ProgressBar { Minimum = 0, Maximum = session.Total, Value = session.Completed, Height = 8, Margin = new Thickness(0, 0, 0, 16) };
        card.Children.Add(progress);
        var guess = MemorySecret("Type the exact password", card);
        var feedback = Text("", 13, Accent);
        void Submit()
        {
            if (!MemoryUnlocked || !ReferenceEquals(memoryPractice, session)) return;
            if (guess.Password.Length == 0) { feedback.Text = "Type an answer first."; return; }
            bool correct = session.TryAnswer(guess.Password);
            guess.Clear();
            if (correct) ShowMemoryQuestion();
            else { feedback.Text = "Not correct yet. Try this same card again."; guess.Focus(); }
        }
        var check = Action("Check answer", Submit);
        check.IsDefault = true;
        ModuleDesign.Use(check, ModuleDesign.PrimaryStyle);
        Add(card, feedback, check, Action("End practice", () => ShowMemoryHome()));
        root.Children.Add(Panel(card));
        guess.Focus();
    }

    private void BackupMemoryDeck()
    {
        if (!MemoryUnlocked) return;
        try
        {
            var dir = Path.Combine(Path.GetDirectoryName(MemoryPath)!, "memory-backups");
            var filename = $"memory-deck-{DateTime.Now:yyyyMMdd-HHmmss}-{Guid.NewGuid():N}.zvault";
            memoryStore!.Export(Path.Combine(dir, filename));
            ShowMemoryHome("Encrypted backup saved to " + dir + ". Copy it to a separate drive for recovery.");
        }
        catch { ShowMemoryHome("Backup failed. The active encrypted deck was not changed."); }
    }
}
