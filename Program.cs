using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace FileButler
{
     // These classes represent the structure of our appsettings.json file.
     public class SortingRule
     {
          public string FolderName { get; set; } = "";
          public List<string> Extensions { get; set; } = new List<string>();
     }

     public class AppSettings
     {
          public string SourceDirectory { get; set; } = "";
          public List<SortingRule> Rules { get; set; } = new List<SortingRule>();
     }

     class Program
     {
          static void Main(string[] args)
          {
               // --- Configuration Setup ---
               // Build a configuration object from our appsettings.json file.
               IConfiguration config = new ConfigurationBuilder()
                   .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                   .Build();

               // Bind the configuration to our strongly-typed AppSettings class.
               var appSettings = new AppSettings();
               config.Bind(appSettings);

               Console.ForegroundColor = ConsoleColor.Cyan;
               Console.WriteLine("--- The File Butler ---");
               Console.WriteLine($"Watching: {appSettings.SourceDirectory}\n");
               Console.ResetColor();

               // --- Core Logic ---
               try
               {
                    // 1. Check if the source directory exists.
                    if (!Directory.Exists(appSettings.SourceDirectory))
                    {
                         throw new DirectoryNotFoundException($"Source directory not found: {appSettings.SourceDirectory}");
                    }

                    // 2. Get all files in the source directory.
                    var files = Directory.GetFiles(appSettings.SourceDirectory);
                    int filesMoved = 0;

                    Console.WriteLine($"Found {files.Length} files to process...");

                    // 3. Loop through each file.
                    foreach (var file in files)
                    {
                         var fileInfo = new FileInfo(file);
                         var fileExtension = fileInfo.Extension.ToLower();

                         // 4. Loop through our rules to find a match.
                         foreach (var rule in appSettings.Rules)
                         {
                              if (rule.Extensions.Contains(fileExtension))
                              {
                                   // A match is found! Prepare to move the file.
                                   var destinationDirectory = Path.Combine(appSettings.SourceDirectory, rule.FolderName);

                                   // Create the destination folder if it doesn't exist.
                                   Directory.CreateDirectory(destinationDirectory);

                                   var destinationPath = Path.Combine(destinationDirectory, fileInfo.Name);

                                   // Move the file.
                                   File.Move(file, destinationPath);

                                   Console.ForegroundColor = ConsoleColor.Green;
                                   Console.WriteLine($"MOVED: '{fileInfo.Name}' -> '{rule.FolderName}'");
                                   Console.ResetColor();

                                   filesMoved++;
                                   break; // Stop checking rules for this file and move to the next file.
                              }
                         }
                    }

                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine($"\n✅ Done! Moved {filesMoved} file(s).");
                    Console.ResetColor();

               }
               catch (Exception ex)
               {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($"\n❌ An error occurred: {ex.Message}");
                    Console.ResetColor();
               }
          }
     }
}
