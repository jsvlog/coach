using System.Diagnostics;
using System.IO;
using System.Threading.Tasks;

public class StockfishService
{
    private Process _stockfish;

    public void StartEngine(string path = "stockfish.exe")
    {
        if (!File.Exists(path)) throw new FileNotFoundException("Stockfish not found!");

        _stockfish = new Process();
        _stockfish.StartInfo.FileName = path;
        _stockfish.StartInfo.UseShellExecute = false;
        _stockfish.StartInfo.RedirectStandardInput = true;
        _stockfish.StartInfo.RedirectStandardOutput = true;
        _stockfish.StartInfo.CreateNoWindow = true;
        _stockfish.Start();

        // Initialize UCI mode
        SendCommand("uci");
        SendCommand("isready");
    }

    public void SendCommand(string command)
    {
        if (_stockfish != null && !_stockfish.HasExited)
        {
            _stockfish.StandardInput.WriteLine(command);
            _stockfish.StandardInput.Flush();
        }
    }

    public async Task<string> GetBestMoveAsync(string fen, int depth = 15)
    {
        SendCommand($"position fen {fen}");
        SendCommand($"go depth {depth}");

        return await Task.Run(() =>
        {
            string line;
            while ((line = _stockfish.StandardOutput.ReadLine()) != null)
            {
                if (line.StartsWith("bestmove"))
                {
                    // Format: "bestmove e2e4 ponder ..."
                    return line.Split(' ')[1];
                }
            }
            return null;
        });
    }

    // A simple mock for the "Coach" explanation. 
    // In a real app, you would send the 'fen' and 'bestMove' to an LLM API (OpenAI/Gemini).
    public string GetCoachExplanation(string bestMove, double eval)
    {
        if (eval > 1.0) return $"Strong position! Moving {bestMove} consolidates your advantage.";
        if (eval < -1.0) return $"Careful, you are under pressure. {bestMove} is the best defense.";
        return $"The game is balanced. {bestMove} is a solid developing move to control the center.";
    }
}