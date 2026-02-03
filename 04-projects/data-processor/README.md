# Data Processor Project

A console application that processes CSV files and generates reports.

## Features

- Read CSV files
- Process and transform data
- Generate summary reports
- Export to JSON

## Project Structure

```
data-processor/
├── Models/
│   └── Person.cs
├── Services/
│   └── IFileService.cs
│   └── FileService.cs
│   └── IDataProcessor.cs
│   └── DataProcessor.cs
├── Program.cs
└── data-processor.csproj
```

## Running the Project

```bash
cd 04-projects/data-processor
dotnet run
```

## Learning Objectives

- File I/O operations
- CSV parsing
- Data transformation
- Console application architecture
- Error handling
