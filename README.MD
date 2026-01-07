# QA Challenge

To demonstrate these specific skills within a .NET Framework 4.8 environment using C# 7.3,
I'll provide a clean, testable example. This example includes a simple service and a corresponding
unit test that showcases coding standards, QA awareness (unit testing), and a design that is straightforward to refactor or extend.
Since we are in a .NET 4.8 context, we'll use a classic NUnit.

## Current project structure.

The project consists of one .net solution and two projects, one contains the logic and the other contains the tests.
The main project consists of simple file readers based on the interface IFileReader.
One file reader for provider A, another file reader for Provider B. The sample files are located in the assets folder in
the test project.

The project can be loaded using Visual Studio 2022, Visual Studio 2026 or Visual Studio code.

## Objective.

Follow the exercises. The exercises include implementing simple tests, implementing logic, and improving
the existing code and the research of frameworks.

This solution has many potential improvements related to best practices and refactoring in both projects.
Any improvement done that helps to make the code reusable and maintainable is going to be evaluated.  
We don't just want code that solves the exercises and assume this project in theory is going to have many more providers and file formats.
Fell free to include any nuget packages that you think are useful.

You can send a pull request, a link of the cloned repo or a zip with your solution. Write an email with the url of the PR, git repo or zip file to the email address:
ernesto.ortiz@hiasotware.com

## The sample files and the interface.

The sample files are located in the assets folder in the test project. And the files contain information we need to be imported in our system.
In this case the interface `IFileReader` has the method containing the class structure we need to import the content of the file.

Each file reader returns the class FileInformation. The class FileInformation contains the following.

* The date
* A list of attribute values.

The files itself might contain information that is not going to be useful. We only want statistics, revenue, tax, and restaurant income. Anything else must be discarded.

### Provider A

The provider A sends files using an XML format. As you can see in the screenshot,
we only want the selected information.![img.png](img.png)

In this example. The class if filled out with the following information.

FileInformation → Date: The date.
FileInformation → Data: A list of five elements.

| Attribute                          |   Value   |
|------------------------------------|:---------:|
| STATS\|TOTAL RESERVATIONS          |    10     |
| STATS\|TOTAL RESERVATIONS BY GROUP |    20     |
| STATS\|OCCUPIED ROOMS              |    50     |
| REVENUE\|AMEX                      |  2322.23  |
| REVENUE\|MASTERCARD                | 211222.23 |
| REVENUE\|VISA                      | 21128.23  |

### Provider B

The provider B sends files using a text format whose date is defined in a grid. As you can see in the screenshot,
we only want the selected information.![img_1.png](img_1.png)
Later in the exercise you need to improve the logic for new file formats.

In this example. The class if filled out with the following information.

FileInformation → Date: The date from the second line.
FileInformation → Data: A list of five elements.

| Attribute             |   Value   |
|-----------------------|:---------:|
| STATS\|OCCUPIED ROOMS |    12     |
| STATS\|RESERVED ROOMS |    23     |
| STATS\|CANCELED ROOMS |    53     |
| REVENUE\|AMEX         | 23241.00  |
| REVENUE\|VISA         | 122241.00 |

## Restrictions.

You can change anything on the project except.

* You can't change the interface IFileReader, class FileData and class FileInformation. Assume this interface is a part of a legacy project.
* You can't modify the sample files.
* You can use any external library in nuget as long as the tests uses xunit.

## Exercise 1. Implement a XML file reader.

The class FileReaderProviderA has an empty method, and this class has the test FileReaderProviderAText.
Implement the method that reads the XML file and fills the FileData object with the information.
The test should be successful when you implement the method.

## Exercise 2. Implement the tests in FileReaderProvierBTest.

There is an existing class FileReaderProviderB that reads the file sampleFileB1.txt. At this moment this is the only file format, and for a while
the reader worked with no issues.

Fill out the test code at FileReaderProviderBTest.cs, make sure we only want the net value column of stats and revenue.

## Exercise 3. New format and refactoring.

Provider B is updating their systems. The old clients are sending the file as exercise 2.
The new clients are going to send a zip file (assets/sampleFileB2.zip). The zip file contains three files.

* SampleFileClosingReport.txt. This is a file similar as sampleFileB1, but it has a different format. For this file we want revenue, statistics, and tax data, discard the forecast
  content. For the tax information user the prefix "TAX"

* SampleFileRevenueRestaurantReport.txt. This is a pos file that we need to import into the system. In this example the
  attribute values should be the following. The prefix to use is "POS"

| Attribute                    |  Value  |
|------------------------------|:-------:|
| POS\|NON ALCOHOLIC BEVERAGES | 1211.22 |
| POS\|ALCOHOLIC BEVERAGES     | 2311.11 |
| POS\|BREAKFAST               |  4522   |  
| POS\|DINNER                  |  6544   |  

* Disclaimer.txt. This file must be discarded.

Improve the method FileReaderProviderB to handle both versions. Version 1 consists of a file similar as sampleFileB1.txt,
and the second version is a file like sampleFileB2.zip. Fell free to do any improvement, but the method FileReaderProviderB→GetFileData will
receive both versions, and it is not possible to implement a new class with interface IFileReader.

The result for version 2 will be the merged data of the stats/revenue report plus the tax report. Something like this.

| Attribute                    |  Value   |
|------------------------------|:--------:|
| STATS\|OCCUPIED ROOMS        |    12    |
| STATS\|RESERVED ROOMS        |    20    |
| STATS\|CANCELED ROOMS        |    30    |
| REVENUE\|AMEX                |  123.00  |
| REVENUE\|VISA                | 24342.00 |
| TAX\|ROOM SALES TAX          |    10    |
| TAX\|MISC SATE SALES TAX     |    15    |
| POS\|NON ALCOHOLIC BEVERAGES |  231.22  |
| POS\|ALCOHOLIC BEVERAGES     |  245.11  |

Also, implement the logic in FileReaderProviderBTest to handle both file versions.