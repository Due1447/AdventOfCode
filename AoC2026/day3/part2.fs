module Day3Part2

open System
open System.IO

let run() =

  let path = @"day3/input.txt"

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

  let foundSquare =
    seq{
      for row,col in trees do
        for a in -(rows-1) .. rows-1 do
          for b in -(cols-1) .. cols-1 do
            if a <> 0 || b <> 0 then
              let tr = (row + a, col + b)
              let bl = (row + b, col - a)
              let br = (row + a + b, col + b - a)

              if Set.contains tr trees && Set.contains bl trees && Set.contains br trees then
                yield [ (row, col); tr; bl; br] |> List.sort

    } |> Set.ofSeq


  printfn "%A" foundSquare.Count