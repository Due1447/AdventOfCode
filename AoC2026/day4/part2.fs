module Day4Part2

open System
open System.IO

let run() =

  let path = @"day4/input.txt"

  // let path = @"day4/test/test2.txt"

  let input = File.ReadLines path |> String.concat "" |> Seq.toList

  let works barcode num =
    [0 .. num-1]
    |> Seq.forall (fun k ->
        let group =
          seq{
            for i,c in Seq.indexed barcode do
              if i % num = k && c <> '?' then
                yield c
          }
        let colours = group |> Seq.distinct |> Seq.length
        colours <= 1
    )
    
  let instructions barcode=
    let allWork =
      seq{
      for n in [1 .. (Seq.length barcode)] do
        if works barcode n then
          yield n
      }
    Seq.head allWork

  let totalInstructions inp =
    let instr =
      seq {
        for barcode in inp do
          yield instructions barcode
      }
    Seq.sum instr

  printfn "%A" (instructions input)