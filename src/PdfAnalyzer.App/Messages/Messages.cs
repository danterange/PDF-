using PdfAnalyzer.Core.Models;

namespace PdfAnalyzer.App.Messages;

public record DocumentOpenedMessage(string FilePath, bool IsLeft);
public record PageSelectedMessage(int PageNumber, bool IsLeft);
public record SearchResultSelectedMessage(SearchResult Result);
public record OperatorSelectedMessage(ContentOperator Operator);
public record CompareRequestedMessage;
public record LanguageChangedMessage(string CultureName);
