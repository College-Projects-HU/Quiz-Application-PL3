module Check

// A very small test helper: every check prints PASS or FAIL and is counted.
let mutable passed = 0
let mutable failed = 0

let test (name: string) (condition: bool) =
    if condition then
        passed <- passed + 1
        printfn "  PASS  %s" name
    else
        failed <- failed + 1
        printfn "  FAIL  %s" name

let section (title: string) =
    printfn ""
    printfn "--- %s ---" title
