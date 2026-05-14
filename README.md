SmartTranslator Pro 🚀

A High-Performance Document Translation System (.docx & .pdf) powered by .NET 8 and Linux Docker.

🌟 Overview

SmartTranslator Pro is a robust desktop application built with WPF and .NET 8. It allows users to translate large-scale Word and PDF documents (handling 400+ pages) with ease. The project follows Clean Architecture principles and integrates a Linux-based Docker translation engine for maximum scalability and performance.

✨ Key Features

Multi-Format Support: Seamlessly translate both Microsoft Word (.docx) and Adobe PDF (.pdf) files.

Massive File Processing: Optimized to handle very large documents by processing text in smart chunks.

Linux Docker Integration: Leverages a local or remote Linux-hosted translation engine for high-speed processing.

Dynamic Language Loading: Automatically fetches available translation languages from the API on startup.

Clean Architecture: Separation of concerns between UI, Business Logic, and Infrastructure.

Database Persistence: Uses SQLite via Entity Framework Core to log translation history and prevent data loss.

🛠 Tech Stack
Client: WPF (C#) | .NET 10

Backend Environment: Linux (Ubuntu/Debian) running via VMware/Docker.

Libraries:

UglyToad.PdfPig: For high-accuracy PDF text extraction.

Xceed.Words.NET: For advanced Word document manipulation.

QuestPDF: For professional document layout and generation.

Database: SQLite with Entity Framework Core.

Architecture: Clean Architecture & Repository Pattern.


🏗 System Architecture

The project is designed to be environment-agnostic:

Extraction Layer: Extracts raw text from .docx or .pdf on the Windows client.

Processing Layer: Splits text into chunks to respect API limits.

Translation Layer: Sends requests to the Docker Container running on a Linux virtual machine.

Generation Layer: Reconstructs the translated text into a formatted .docx file, preserving Right-to-Left (RTL) formatting for Arabic.


🚀 Getting Started

1. Backend Setup (Linux)
Ensure your Docker engine is running on your Linux environment (Kali/Ubuntu):

Bash

docker run -p 5000:5000 libretranslate/libretranslate
2. Configuration
Update the API endpoint in your appsettings.json or TranslationService.cs with your Linux IP address:

C#
private string _apiBaseUrl = "http://YOUR_LINUX_IP:5000/";
3. Running the App
Clone the repository.

Build the solution in Visual Studio 2022.

Run the application, select your document, and start translating!



👨‍💻 Author

Yossef Mohamed

Professional Backend Developer

Microsoft Certified Software Engineer

Specialized in .NET Ecosystem & Cloud Infrastructure