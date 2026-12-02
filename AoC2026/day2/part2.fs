module Day2Part2

open System.IO

let run() =
  let path = @"day2/input.txt"

  let input = File.ReadLines path |> Seq.head |> Seq.toList

  let posIndex c =
    match c with
    | 'r' -> 0
    | 'o' -> 1
    | 'y' -> 2
    | 'g' -> 3
    | 'b' -> 4
    | 'v' -> 5
    | _ -> failwith "Fake waypoint 5head"

  let sortOrder c =
    match c with
    | 'r' -> 0
    | 'v' -> 1
    | 'b' -> 2
    | 'g' -> 3
    | 'y' -> 4
    | 'o' -> 5
    | _ -> failwith "Fake waypoint 5head"

  let dist a b =
    if b - a <= 0 then
        6 + (b - a)
    else
        b - a

  let rec walk a acc rest =
    match rest with
    | [] -> acc
    | b::rest' -> walk b (acc + dist (posIndex a) (posIndex b)) rest'

  let sortedInput = List.sortBy sortOrder input
  
  printfn "%A" (walk 'r' 0 sortedInput)