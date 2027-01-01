# Two uses of the same table

[By](README.md) · [Syntax](Grammar.md) · [Festival script](../DeploymentTests/Festival.mas)

A screening shows a trailer before the feature. How many tickets were sold for each feature, and how many ticket holders saw the trailer for each film?

**Movie**

| MovieID | Title |
|---:|---|
| 1 | The Last Train to Paris |
| 2 | A Thief in the Orchestra |
| 3 | The Midnight Premiere |

**Screening**

| ScreeningID | Feature | Trailer | Tickets |
|---:|---:|---:|---:|
| 1 | 1 | 2 | 80 |
| 2 | 2 | 3 | 4 |
| 3 | 1 | 3 | 18 |
| 4 | 2 | 1 | 30 |

## Declare what the dataset supplies

```mas
model Festival

table Movie(key MovieID: Int32, Title: String)
table Screening(key ScreeningID: Int32, Feature: Movie, Trailer: Movie, Tickets: Int64)
```

`key MovieID` identifies a movie. Writing `Feature: Movie` means each value in `Feature` must match a `MovieID`. The same rule applies to `Trailer`. The two references can select different movies in the same screening.

By describes the tables it expects. The application supplies the data and chooses where to read it.

## Choose a reference

Append these lines to the model.

```mas
sold = sum(Screening.Tickets)

show sold by Screening.Feature
show sold by Screening.Trailer
```

Here are the two reports side by side, with the movie titles for reference.

| MovieID | Title | As feature | As trailer |
|---:|---|---:|---:|
| 1 | The Last Train to Paris | 98 | 30 |
| 2 | A Thief in the Orchestra | 34 | 80 |
| 3 | The Midnight Premiere | — | 22 |

The Midnight Premiere appears in both reports because it belongs to `Movie`. The dash means there were no screenings of that feature. A screening with no tickets sold would give zero.

## Use both references together

```mas
show sold by Screening.Feature across Screening.Trailer
```

| Feature \\ Trailer | 1 | 2 | 3 |
|---:|---:|---:|---:|
| 1 | — | 80 | 18 |
| 2 | 30 | — | 4 |
| 3 | — | — | — |

What fraction of each feature's audience saw each trailer?

```mas
share = sold / sold[Screening.Trailer: all]
show share by Screening.Feature across Screening.Trailer
```

The denominator keeps the feature and includes every trailer. For feature 1 and trailer 3 the fraction is 18/98. For feature 2 and the same trailer it is 4/34.

## Keep the reference when you need it

Suppose another calculation needs the films selected as features. Give that selection a name.

```mas
films = selected Screening.Feature
show sold by films
```

This gives the **As feature** column above. Each film still tells By which column of `Screening` to use. Passing the film through a function preserves that information.

```mas
same(Movie film) = film
copy = same(m) for m in films
show sold by copy
```

Compare that with `m.MovieID for m in films`. You get the keys 1, 2 and 3 when all three films are selected. Those integers alone cannot tell By whether to group tickets by feature or trailer.

What if the selection includes films from **either** reference?

```mas
bothLists = films union selected Screening.Trailer
show sold by Screening.Feature in bothLists
show sold by Screening.Trailer in bothLists
```

`bothLists` contains movies. It has no single reference to use for grouping, so each report supplies one. The `in` clause restricts the selection already in effect on that reference. A union containing every selected feature therefore leaves the feature selection unchanged.

## Reference rules

- A table may refer to another table declared later in the file. It can also refer to itself.
- A referenced table needs one non-null scalar key. Each reference is a separate, required column. A missing or unmatched key fails the check.
- A table can supply numbers and also be referenced. A refund can refer to a screening through `Original: Screening` while `sold` still reads `Screening.Tickets`.
- Refer to a column as `Table.Column`. Each part can be quoted separately with backticks.
- A separately named `role` remains useful when the same analysis must be applied through different relationships. See [the flight example](../DeploymentTests/Applications.md).
