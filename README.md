# FolderSync Program
Program that synchronizes two folders in C#.

## Description
FolderSync is a C# console application that performs a one-way, periodic synchronization of content between two folders: the source folder and the replica folder. the program ensures that the replica folder match with source folder. All the file operations (creation, modification, deletion) are logged both to a log file and to the console.  

## Table of Contents
- [The task statement](#the-task-statement)
- [Features](#features)
- [Requirements](#requirements)
- [Flow](#flow)
- [Installation](#installation)
- [Usage](#usage)
- [Structure](#structure)

## The task statement  
Implement a program that synchronizes two folders: source and replica. 
- The program should maintain a full, identical copy of source folder at replica folder;
- Solve the test task by writing a program in C#;
- Synchronization must be one-way: after the synchronization content of the replica folder should be modified to exactly match content of the source folder;
- Synchronization should be performed periodically;
- File creation/copying/removal operations should be logged to a file and to the console output;  
-  Folder paths, synchronization interval and log file path should be provided using the command line arguments;
- It is undesirable to use third-party libraries that implement folder synchronization;
- It is allowed (and recommended) to use external libraries implementing other well known algorithms. For example, there is no point in implementing yet another function that calculates MD5 if you need it for the task – it is perfectly acceptable to use a third-party (or built-in) library;
- The solution should be presented in the form of a link to the public GitHub repository.  

## Features
- One-way synchronization;
- Interactive command-line interface
- Command-line arguments provide folder paths, synchronization interval and log file path;
- Comprehensive logging of all file operations;
- File comparison using name, size, modification date and MD5;

## Requirements
- .NET 10.0 SDK or later
- Windows, Linux, or macOS with .NET runtime installed
- No additional libraries required


## Flow
1. Show welcome message and instructions  
2. Read and validate command-line arguments  
3. Initialize FolderSync 
4. Start infinite synchronization loop  
   - Synchronize folders  
   - Log operations (copy/update/delete)  
   - Wait for specified interval
5. Show Log info  
6. Repeat continuously


## Installation
1. Clone this repository;
2. Inside the repo folder navigate to the project folder:

    ```
    cd src/FolderSyncProgram
    ```
2. Build the project: 

    ```bash 
    dotnet build 
    ```


## Usage

Before running the program, make sure the source folder exists.

To run the program you will need to be inside the FolderSyncProgram folder:

```bash
cd src/FolderSyncProgram
```
And define the arguments:

1. The path for the source folder;
2. The path for the replica folder;
3. The time in seconds that the program will run;
4. The path for the log file.

Then, in the command-line you will write the arguments. 
Example:

```bash
dotnet run "C:\source" "C:\replica" 60 "C:\log.txt"
```

Then you will see in the command-line that your arguments are correctly read.  

```
Source Folder Path: C:\source
Replica Folder Path: C:\replica
Time: 60
Log File Path: C:\log.txt
Folder Sync started...
```

## Structure

```
FolderTestTask/
├── src/
|   ├── CopyUpdateContent.cs
|   ├── DeleteContent.cs
|   ├── FileContentComparer.cs
|   ├── FolderSync.cs
|   ├── FolderSyncProgram.csproj
|   ├── Logger.cs
|   ├── LoopHelper.cs
|   └── Program.cs
├── .gitignore
├── FolderTestTask.sln
└── README.md

```
