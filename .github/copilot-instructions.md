# Repository instructions

## C# formatting

- For fluent API chains, indent every method called after `Window()` one level farther than `Window()`. Call to `.Result()` unindents the following code.

## Unit tests

- Define expected values in an `expected` variable during the `Arrange` phase.
- Define observed values in an `actual` variable during the `Act` phase.
