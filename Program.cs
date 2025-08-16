using System.CommandLine;
using System.IO;
using System.Linq;

var bundleOption = new Option<FileInfo>( new[] { "--output", "-o" }, "File path and name");
var languageOption = new Option<string>(new[] { "--language", "-l" },
    "Comma-separated list of programming languages (e.g., 'C#,JavaScript'). Use 'all' to include all files.");
languageOption.IsRequired = true;  // הגדרת האפשרות כדרישה
var noteOption = new Option<bool>(new[] { "--note", "-n" }, "הוספת מקור הקובץ כהערה בקובץ המאוחד");
var removeEmptyLinesOption = new Option<bool>(new[] { "--remove-empty-lines", "-rel" }, "מחיקת שורות ריקות");
var sortOption = new Option<string>(new[] { "--sort", "-s" }, () => "name", "סדר העתקת קבצים לפי סוג או שם");
var authorOption = new Option<string>(new[] { "--author", "-a" }, "שם היוצר שיופיע בראש הקובץ המאוחד");
var bundleCommand = new Command("bundle", "Bundle code files to a single file");
var createRspCommand = new Command("create-rsp", "create a response file");


bundleCommand.AddOption(bundleOption);
bundleCommand.AddOption(languageOption);
bundleCommand.AddOption(noteOption);
bundleCommand.AddOption(sortOption);
bundleCommand.AddOption(removeEmptyLinesOption);
bundleCommand.AddOption(authorOption);

// הגדרת SetHandler
bundleCommand.SetHandler((FileInfo output, string languages,bool note,string sort,bool removeEmptyLines, string author) =>
{
    try
    {
        // בדיקה אם המשתמש בחר "all"
        bool includeAll = languages == "all";

        // הגדרת תיקיית קבצים - לדוגמה, תיקיית עבודה נוכחית
        var directoryPath = Directory.GetCurrentDirectory();
        Console.WriteLine($"Searching in directory: {directoryPath}");

        // קבלת כל הקבצים בתיקיה
        var allFiles = Directory.GetFiles(directoryPath);
        Console.WriteLine($"Found {allFiles.Length} file(s) in the directory.");

        // הפיכת המחרוזת של השפות לרשימה
        var languageList = languages.Split(',').Select(lang => lang.Trim()).ToList();

        // סינון הקבצים לפי השפות שבחר המשתמש
        var filteredFiles = allFiles.Where(file =>
        {
            // אם בחרו "all" - כוללים את כל הקבצים
            if (includeAll)
            {
                return true;
            }

            // סינון לפי שפות
            var fileExtension = Path.GetExtension(file)?.ToLowerInvariant(); // הופך לסיומת קטנה
            Console.WriteLine($"Checking file: {file}, Extension: {fileExtension}");

            if (languageList.Contains("C") && (fileExtension == ".c" || fileExtension == ".h")) return true;
            if (languageList.Contains("C#") && fileExtension == ".cs") return true;
            if (languageList.Contains("JavaScript") && (fileExtension == ".js" || fileExtension == ".jsx")) return true;
            if (languageList.Contains("Java") && fileExtension == ".java") return true;
            if (languageList.Contains("Python") && fileExtension == ".py") return true;
            if (languageList.Contains("C++") && (fileExtension == ".cpp" || fileExtension == ".h")) return true;
            if (languageList.Contains("Ruby") && fileExtension == ".rb") return true;
            if (languageList.Contains("Go") && fileExtension == ".go") return true;
            if (languageList.Contains("PHP") && fileExtension == ".php") return true;
            if (languageList.Contains("TypeScript") && (fileExtension == ".ts" || fileExtension == ".tsx")) return true;
            if (languageList.Contains("Swift") && fileExtension == ".swift") return true;
            if (languageList.Contains("Kotlin") && fileExtension == ".kt") return true;
            if (languageList.Contains("Rust") && fileExtension == ".rs") return true;
            if (languageList.Contains("Perl") && fileExtension == ".pl") return true;
            if (languageList.Contains("Shell") && fileExtension == ".sh") return true;
            if (languageList.Contains("SQL") && fileExtension == ".sql") return true;

            return false;  // אם לא נמצא תיאור מתאים לשפה
        }).ToList();

        // הדפסת מספר הקבצים שנמצאו לאחר סינון
        Console.WriteLine($"Found {filteredFiles.Count} file(s) matching the selected languages.");

        // אם לא נמצאו קבצים לאחר הסינון
        if (filteredFiles.Count == 0)
        {
            Console.WriteLine("No files found matching the selected languages.");
            return;
        }

        // יצירת קובץ ה-bundle
        using (var bundleFile = File.Create(output.FullName))
        {
            Console.WriteLine($"Creating bundle file at {output.FullName}");

         

            if (sort == "type")
            {
                filteredFiles = filteredFiles
                    .OrderBy(file => Path.GetExtension(file))
                    .ThenBy(file => Path.GetFileName(file))
                    .ToList();
            }
            else // "name" או כל ערך אחר
            {
                filteredFiles = filteredFiles
                    .OrderBy(file => Path.GetFileName(file))
                    .ThenBy(file => Path.GetExtension(file))
                    .ToList();
            }
            // הוספת תוכן הקבצים לקובץ ה-bundle
            using (var bundleWriter = new StreamWriter(bundleFile))
            {
                //הוספת שם יוצר אם נדרש
                if (!string.IsNullOrWhiteSpace(author))
                {
                    bundleWriter.WriteLine($"// Author: {author}");
                    bundleWriter.WriteLine();
                }


                foreach (var file in filteredFiles)
                {
                    Console.WriteLine($"Adding file: {file}");
                    if (note)
                    {
                        var relativePath = Path.GetRelativePath(Directory.GetCurrentDirectory(), file);
                        bundleWriter.WriteLine($"// Source: {relativePath}");
                    }

                    var content = File.ReadAllText(file);
                    if (removeEmptyLines)
                    {
                        var lines = content.Split(Environment.NewLine)
                                           .Where(line => !string.IsNullOrWhiteSpace(line))
                                           .ToArray();

                        foreach (var line in lines)
                        {
                            bundleWriter.WriteLine(line);
                        }
                    }
                    else
                    {
                        bundleWriter.WriteLine(content);
                    }


                }
            }

            Console.WriteLine("Bundle created successfully.");
        }
    }
    catch (DirectoryNotFoundException)
    {
        Console.WriteLine("Error: file path is invalid.");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"An error occurred: {ex.Message}");
    }
}, bundleOption, languageOption,noteOption,sortOption,removeEmptyLinesOption,authorOption);

createRspCommand.SetHandler(() =>
{
try
{
    Console.WriteLine("Let's create a response file for the 'bundle' command.");

        // שאלות למשתמש
        Console.WriteLine("Insert output file path or file name (e.g., bundle.txt or C:\\Projects\\bundle.txt): ");
        var output = Console.ReadLine();
        if (string.IsNullOrWhiteSpace(output))
        {
            Console.WriteLine("❌ Output file is required. You can insert just a file name (saved in current directory) or a full path.");
            return;
        }

        Console.Write("Insert languages (comma-separated, or 'all'): ");
        var languages = Console.ReadLine();
        if (string.IsNullOrWhiteSpace(languages))
        {
            Console.WriteLine("Languages are required.");
            return;
        }

        Console.Write("Add source note? (y/n): ");
        var noteInput = Console.ReadLine();
        bool note = noteInput?.Trim().ToLower() == "y";

        Console.Write("Remove empty lines? (y/n): ");
        var relInput = Console.ReadLine();
        bool removeEmptyLines = relInput?.Trim().ToLower() == "y";

        Console.Write("Sort by name or type? (name/type, defalt is name): ");
        var sort = Console.ReadLine();
        if (string.IsNullOrWhiteSpace(sort) || (sort != "name" && sort != "type"))
        {
            sort = "name";
        }

        Console.Write("Insert author (optional): ");
        var author = Console.ReadLine();
        var command = $"bundle --output \"{output}\" --language \"{languages}\" --sort {sort}";
        if (note) command += " --note";
        if (removeEmptyLines) command += " --remove-empty-lines";
        if (!string.IsNullOrWhiteSpace(author)) command += $" --author \"{author}\"";
        var rspFile = "bundle.rsp";
        File.WriteAllText(rspFile, command);
        Console.WriteLine($"Response file '{rspFile}' created successfully!");
        Console.WriteLine($"Run with: cli @bundle.rsp");

    }
    catch (Exception ex)
    {
        Console.WriteLine($"An error occurred while creating rsp file: {ex.Message}");
    }
});

var rootCommand = new RootCommand("Root command for FileBundler CLI");
rootCommand.AddCommand(bundleCommand);
rootCommand.AddCommand(createRspCommand);


// השתמש ב-InvokeAsync
await rootCommand.InvokeAsync(args);
