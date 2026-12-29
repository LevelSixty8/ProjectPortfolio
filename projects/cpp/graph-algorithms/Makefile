CXX = g++
CXXFLAGS = -Wall -std=c++11

TARGET = dijkstra

SRCS = Main.cpp Graph.cpp Vertex.cpp Edge.cpp

OBJS = $(SRCS:.cpp = .o)

all: $(TARGET)

$(TARGET): $(OBJS)
	$(CXX) $(CXXFLAGS) -o $@ $(OBJS)

%.o: %.cpp
	$(CXX) $(CXXFLAGS) -c $< -o $@

clean:
	rm -f $(TARGET) *.o
