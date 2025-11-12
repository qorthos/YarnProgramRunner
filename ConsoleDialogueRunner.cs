using Yarn;
using Yarn.Compiler;

public class ConsoleDialogueRunner
{
    private readonly Dialogue _dialogue;
    Yarn.Program _yarnProgram;
    IDictionary<string, StringInfo> _stringTable;

    public ConsoleDialogueRunner(CompilationResult result,  IVariableStorage? variableStorage = null)
    {
        _yarnProgram = result.Program;
        _stringTable = result.StringTable;

        _dialogue = new Dialogue(variableStorage ?? new MemoryVariableStore());

        _dialogue.SetProgram(_yarnProgram);

        _dialogue.LineHandler = OnHandleLine;
        _dialogue.OptionsHandler = OnHandleOptions;
        _dialogue.CommandHandler = OnHandleCommand;
        _dialogue.DialogueCompleteHandler = OnHandleDialogueComplete;
        _dialogue.NodeCompleteHandler = async (nodeName) =>
        {
            Console.WriteLine($"[Node complete: {nodeName}]");
            _dialogue.Continue();
            await Task.Yield();
        };
    }

    private async void OnHandleDialogueComplete()
    {
        Console.WriteLine("[Dialogue complete]");
        _dialogue.Continue();
        await Task.Yield();
    }

    private async void OnHandleCommand(Command command)
    {
        Console.WriteLine($"[Command]: {command}");
        _dialogue.Continue();
        await Task.Yield();
    }

    async void OnHandleLine(Line line)
    {
        Console.WriteLine(_stringTable[line.ID].text);
        Console.ReadKey();
        _dialogue.Continue();
        await Task.Yield();
    }

    private async void OnHandleOptions(OptionSet optionSet)
    {
        Console.WriteLine("Choose an option:");
        for (int i = 0; i < optionSet.Options.Length; i++)
        {
            Console.WriteLine($"{i + 1}: {_stringTable[optionSet.Options[i].Line.ID].text}");
        }

        int choice = -1;
        while (choice < 1 || choice > optionSet.Options.Length)
        {
            Console.Write("Enter option number: ");
            var input = Console.ReadLine();
            int.TryParse(input, out choice);
        }
        _dialogue.SetSelectedOption(choice - 1);
        await Task.Yield();
    }

    public async Task Run(string startNode)
    {
        _dialogue.SetNode(startNode);
        _dialogue.Continue();
        while (_dialogue.IsActive)
        {
            await Task.Yield();
        }
    }
}