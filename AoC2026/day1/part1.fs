module Day1Part1

open System
open System.IO

let run() =
  let path = @"day1/input.txt"

  let numbers = File.ReadLines path |> Seq.toList |> List.map int

  let count = Seq.countBy id numbers

  let sortedCount = Seq.sortByDescending snd count

  let top3 = Seq.take 3 sortedCount

  let listTop3 = Seq.toList top3 |> List.map fst

  printfn "%A" (List.reduce ( * ) listTop3 )
