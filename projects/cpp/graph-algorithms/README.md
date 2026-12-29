# Graph Algorithms

**John Johnson · C++ · Arizona State University coursework**

An adjacency-matrix implementation for undirected, unweighted graphs. The program reads a graph, prints the adjacency matrix, identifies vertices of odd degree, and calculates shortest-path distances from each odd-degree vertex.

## Source

- `Main.cpp` — input, graph construction and output.
- `Graph.h` and `Graph.cpp` — adjacency matrix, degree analysis and Dijkstra's algorithm.
- `Vertex.*` and `Edge.*` — supporting data structures preserved from the original submission.
- `Makefile` — original build configuration.

The source files are preserved from the submitted coursework archive. The portfolio README and synthetic example were added for review. No compiled binaries, course test files or local machine metadata are included.

## Build and run

Requires a C++11-compatible compiler and Make.

```sh
make
./dijkstra < examples/path4.txt
```

The first line specifies the number of vertices and edges. Subsequent lines specify pairs of one-based vertex IDs.

For the supplied four-vertex path, the odd-degree vertices are 1 and 4; the distance vectors from those vertices are 0, 1, 2, 3 and 3, 2, 1, 0 respectively. This synthetic example was freshly compiled and executed on December 29, 2026.

## Validation and limitations

The original coursework had a historical result of 221/221 valid-graph cases; the complete original suite was not rerun. The fresh build and path example passed. This is an academic implementation intended for well-formed input. It assumes valid vertex ranges and nonnegative graph sizes; input validation and unreachable-vertex presentation are improvement areas, not production-ready features.
