using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using System.Threading.Tasks;

public partial class MainViewModel : ObservableObject
{
    private readonly StockfishService _engine;

    // Represents the board visually (Simplified for this example as a list of strings)
    // In production, use a dedicated Chess Board UserControl.
    [ObservableProperty]
    private string _fenString;

    [ObservableProperty]
    private string _coachAdvice;

    [ObservableProperty]
    private string _lastMove;

    [ObservableProperty]
    private bool _isThinking;

    // Chat history for the "Coach"
    public ObservableCollection<ChatMessage> ChatHistory { get; } = new();

    public MainViewModel()
    {
        _engine = new StockfishService();
        _engine.StartEngine(); // Ensure stockfish.exe is in the output folder
        FenString = "rnbqkbnr/pppppppp/8/8/8/8/PPPPPPPP/RNBQKBNR w KQkq - 0 1"; // Start Pos
        CoachAdvice = "Welcome! I am your AI Coach. Make a move to begin.";
        ChatHistory.Add(new ChatMessage { Sender = "Coach", Message = CoachAdvice });
    }

    [RelayCommand]
    public async Task UserMadeMove(string moveStandardNotation)
    {
        // 1. Update Board (In real app, update your FEN via a Chess Library here)
        // For demo, we assume the UI passed a valid move string like "e2e4"
        LastMove = moveStandardNotation;
        AddToChat("You", $"I played {moveStandardNotation}");

        // 2. Ask Coach/Engine
        IsThinking = true;
        CoachAdvice = "Analyzing...";

        // Get Engine Analysis
        var bestMove = await _engine.GetBestMoveAsync(FenString);

        // Get "Coach" Persona Explanation
        // NOTE: Here is where you would call your LLM API using the variables: 
        // prompt: $"The user played {moveStandardNotation}. The engine suggests {bestMove}. Explain why."
        var explanation = _engine.GetCoachExplanation(bestMove, 0.5);

        // 3. Update UI
        CoachAdvice = explanation;
        AddToChat("Coach", explanation);

        IsThinking = false;
    }

    private void AddToChat(string sender, string message)
    {
        ChatHistory.Add(new ChatMessage { Sender = sender, Message = message });
    }
}

public class ChatMessage
{
    public string Sender { get; set; }
    public string Message { get; set; }
    public string Color => Sender == "Coach" ? "#4CAF50" : "#2196F3"; // Green for coach, Blue for user
}