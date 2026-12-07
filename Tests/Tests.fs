module Tests

open Xunit
open Text_Analyzer.Services.ParagraphAnalysis

[<Fact>]
let ``Counts a single paragraph`` () =
    Assert.Equal(1, paragraphCount "Hello world.")

[<Fact>]
let ``A single newline does not separate paragraphs`` () =
    Assert.Equal(1, paragraphCount "Hello\nWorld")

[<Fact>]
let ``Counts two paragraphs`` () =
    Assert.Equal(2, paragraphCount "First paragraph.\n\nSecond paragraph.")

[<Fact>]
let ``Counts multiple paragraphs`` () =
    Assert.Equal(3, paragraphCount "First.\n\nSecond.\n\nThird.")

[<Fact>]
let ``Returns zero for an empty string`` () =
    Assert.Equal(0, paragraphCount "")

[<Fact>]
let ``Returns zero for whitespace only`` () =
    Assert.Equal(0, paragraphCount "   ")

[<Fact>]
let ``Returns zero for null`` () =
    Assert.Equal(0, paragraphCount null)

[<Fact>]
let ``Handles Windows line endings`` () =
    Assert.Equal(2, paragraphCount "First.\r\n\r\nSecond.")

[<Fact>]
let ``Handles old Mac line endings`` () =
    Assert.Equal(1, paragraphCount "First.\rSecond.")

[<Fact>]
let ``Handles whitespace between paragraphs`` () =
    Assert.Equal(2, paragraphCount "First.\n \t\nSecond.")

[<Fact>]
let ``Ignores leading and trailing blank lines`` () =
    Assert.Equal(1, paragraphCount "\n\nFirst paragraph.\n\n")