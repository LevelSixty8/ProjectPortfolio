# Intermediate Representation Generator

**John Johnson · C++ · Arizona State University coursework**

Student-authored parser implementation that translates a small imperative language into a linked intermediate representation of instructions for subsequent execution. It handles variable declarations, arithmetic expressions, assignments, input/output and conditional, loop and switch control flow.

## Source

[`parser.cc`](parser.cc) is the later archived coursework implementation (April 30, 2026). It includes the parser, variable-location mapping, instruction construction, and control-flow linkage. It is distinct from the instructor-supplied lexer, input buffer and execution framework.

**Publication scope:** Only the student's own implementation is included. The course framework, instructor-provided samples and test fixtures are deliberately omitted. This is a source review sample, **not a standalone public executable**.

## Build and validation

For an authorized copy of the matching course framework, place the student's `parser.cc` alongside the supplied lexer, input-buffer and execution sources and headers. The privately verified build command was:

```sh
g++ -std=c++11 -Wall parser.cc lexer.cc inputbuf.cc execute.cc -o ir-demo
```

The earlier course result was 201/201. On December 29, 2026, the later archived version compiled using the original framework and produced exact expected output for all 33 matching test inputs and outputs recovered from the archive. This is a limited fresh subset, not a repeat of the full historical suite. Compiler warnings were in the supplied lexer/input buffer. The restricted framework and fixtures remain private.
