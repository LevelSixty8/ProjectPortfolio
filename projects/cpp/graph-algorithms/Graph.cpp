#include "Graph.h"
#include <iostream>
#include <climits>

Graph::Graph(int n) {
    numVertices = n;
    adjMatrix = new int*[numVertices];
    for (int i = 0; i < numVertices; i++) {
            adjMatrix[i] = new int[numVertices];
            for (int j = 0; j < numVertices; j++) {
                adjMatrix[i][j] = 0;
            }
       }
}

Graph::~Graph() {
    for (int i = 0; i < numVertices; i++) {
        delete[] adjMatrix[i];
    }
    delete[] adjMatrix;
}

void Graph::addEdge(int x, int y) {
    adjMatrix[x][y] = 1;
    adjMatrix[y][x] = 1;
}

void Graph::printAdjMatrix() {
    std::cout << "\t\tThe adjacency matrix of G:" << std::endl;
    for (int i = 0; i < numVertices; i++) {
        for (int j = 0; j < numVertices; j++) {
            std::cout << adjMatrix[i][j] << " ";
        }
        std::cout << std::endl;
    }
}

void Graph::getOddDegreeVertices(int* &oddVertices, int &oddCount) {
    int* degrees = new int[numVertices];
    for (int i = 0; i < numVertices; i++) {
        degrees[i] = 0;
        for (int j = 0; j < numVertices; j++) {
            degrees[i] += adjMatrix[i][j];
        }
    }

    oddCount = 0;
    for (int i = 0; i < numVertices; i++) {
        if (degrees[i] % 2 == 1) {
            oddCount++;
        }
    }

    oddVertices = new int[oddCount];
    int index = 0;
    for (int i = 0; i < numVertices; i++) {
        if (degrees[i] % 2 == 1) {
            oddVertices[index++] = i;
        }
    }
    delete[] degrees;
}

void Graph::dijkstraFrom(int start) {
    int* dist = new int[numVertices];
    bool* visited = new bool[numVertices];

    for (int i = 0; i < numVertices; i++) {
        dist[i] = INT_MAX;
        visited[i] = false;
    }
    
    dist[start] = 0;
    for (int count = 0; count < numVertices -1; count++) {
        int minDist = INT_MAX;
        int x = -1;
        for (int i = 0; i < numVertices; i++) {
            if (!visited[i] && dist[i] <= minDist) {
                minDist = dist[i];
                x = i;
            }
        }
        if (x == -1) break;
        visited[x]= true;
        for (int y = 0; y < numVertices; y++) {
            if (!visited[y] && adjMatrix[x][y] && dist[x] != INT_MAX && dist[x] + 1 < dist[y]) {
                dist[y] = dist[x] + 1;
            }
        }
    }
    std::cout << "\t\tSingle source shortest path lengths from node " << (start + 1) << std::endl;
    for (int i = 0; i < numVertices; i++) {
        std::cout << " " << (i + 1) << ": " << dist[i] << std::endl;
    }
    delete[] dist;
    delete[] visited;
}