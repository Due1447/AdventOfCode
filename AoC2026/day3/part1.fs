module Day3Part1

open System
open System.IO

let run() =

  let path = @"day3/input.txt"

  //let path = @"day3/test/testinput9.txt"

  let indexedInput = File.ReadLines path |> Seq.indexed |> Seq.toList

  let treePos=
    seq{
      for row, line in indexedInput do
      for col, ch in Seq.indexed line do
        if ch = '#' then
          yield row,col
    }    
  
  let trees = Set.ofSeq treePos

  let rows = indexedInput |> Seq.length
  let cols = indexedInput |> Seq.head |> snd |> Seq.length

  let maxSlide row col = min (rows - 1 - row) (cols - 1 - col)

  let foundSquare =
    seq{
        for row,col in trees do
          for s in 1 .. maxSlide row col do
            if Set.contains (row + s, col) trees && Set.contains (row, col + s) trees && Set.contains (row + s, col + s) trees then
              yield 1
    }


  printfn "%A" (Seq.length foundSquare)