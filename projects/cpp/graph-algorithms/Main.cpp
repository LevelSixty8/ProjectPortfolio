#include "Graph.h"
#include <iostream>

int main() {
    int numOfVertices;
    int numOfEdges;

    if (!(std::cin >> numOfVertices >> numOfEdges)) {
        std::cout << "Input not found or invalid!" << std::endl;
        return 1;
    }

    Graph G(numOfVertices);

    for (int i = 0; i < numOfEdges; i++) {
        int x, y;
        std::cin >> x >> y;
        G.addEdge(x - 1, y - 1);  // convert to 0-based
    }

    G.printAdjMatrix();

    int* oddVertices = nullptr;
    int oddCount = 0;
    G.getOddDegreeVertices(oddVertices, oddCount);

    std::cout << "\t\tThe odd degree vertices in G:" << std::endl;
    std::cout << "O = { ";
    for (int i = 0; i < oddCount; i++) {
        std::cout << (oddVertices[i] + 1) << " ";  // back to 1-based
    }
    std::cout << "}" << std::endl;

    for (int i = 0; i < oddCount; i++) {
        std::cout << std::endl;
        G.dijkstraFrom(oddVertices[i]);
    }

    delete[] oddVertices;
    return 0;
}
