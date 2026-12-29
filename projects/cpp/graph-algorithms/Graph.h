#ifndef GRAPH_H
#define GRAPH_H

class Graph {
private:
    int** adjMatrix;     // Adjacency matrix
    int numVertices;     // Number of vertices

public:
    Graph(int n);                 // Constructor
    ~Graph();                    // Destructor

    void addEdge(int u, int v);  // Add undirected edge
    void printAdjMatrix();       // Print the adjacency matrix
    void getOddDegreeVertices(int* &oddVertices, int &oddCount); // Fill odd-degree vertices
    void dijkstraFrom(int start); // Run Dijkstra’s from a given node (0-indexed)
};

#endif // GRAPH_H
