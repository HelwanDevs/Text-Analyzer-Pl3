
#load "Service/ParagraphAnalysis.fs"

open Text_Analyzer.Services.ParagraphAnalysis

let testCases : (string * int) list = [
    ("Hello world.", 1)
    ("Hello\nWorld", 1)
    ("First paragraph.\n\nSecond paragraph.", 2)
    ("First.\n\nSecond.\n\nThird.", 3)
    ("", 0)
    ("   ", 0)
    (null, 0)
    ("First.\r\n\r\nSecond.", 2)
    ("First.\rSecond.", 1)
    ("First.\n \t\nSecond.", 2)
    ("\n\nFirst paragraph.\n\n", 1)
]

for input, expected in testCases do
    let actual = paragraphCount input

    if actual = expected then
        printfn "PASS: Expected %d, Got %d" expected actual
    else
        printfn "FAIL: Expected %d, Got %d" expected actual
