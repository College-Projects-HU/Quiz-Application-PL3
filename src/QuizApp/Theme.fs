module Theme

open System.Drawing

// ------------------------------------------------------------
// Colours and fonts of the window
// ------------------------------------------------------------

let background = Color.FromArgb(243, 246, 250)
let card = Color.White
let header = Color.FromArgb(30, 58, 95)
let accent = Color.FromArgb(37, 99, 235)
let text = Color.FromArgb(30, 41, 59)
let muted = Color.FromArgb(100, 116, 139)
let correct = Color.FromArgb(21, 128, 61)
let wrong = Color.FromArgb(185, 28, 28)
let skipped = Color.FromArgb(180, 83, 9)
let correctRow = Color.FromArgb(220, 252, 231)
let wrongRow = Color.FromArgb(254, 226, 226)
let skippedRow = Color.FromArgb(254, 243, 199)

let font (size: int) (bold: bool) =
    if bold then
        new Font("Segoe UI", float32 size, FontStyle.Bold)
    else
        new Font("Segoe UI", float32 size, FontStyle.Regular)

let textColor (outcome: Results.Outcome) =
    match outcome with
    | Results.Right -> correct
    | Results.Wrong -> wrong
    | Results.NotAnswered -> skipped

let rowColor (outcome: Results.Outcome) =
    match outcome with
    | Results.Right -> correctRow
    | Results.Wrong -> wrongRow
    | Results.NotAnswered -> skippedRow
