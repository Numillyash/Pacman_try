using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;

namespace GraphLib
{
    public class GeneratePath
    {
        /// <summary>
        /// Граф
        /// </summary>
        public class Graph
        {
            /// <summary>
            /// Список вершин графа
            /// </summary>
            public List<GraphVertex> Vertices { get; }

            /// <summary>
            /// Конструктор
            /// </summary>
            public Graph()
            {
                Vertices = new List<GraphVertex>();
            }

            /// <summary>
            /// Добавление вершины
            /// </summary>
            /// <param name="vertexName">Имя вершины</param>
            public void AddVertex(int x, int y)
            {
                Vertices.Add(new GraphVertex(x, y));
            }

            /// <summary>
            /// Поиск вершины
            /// </summary>
            /// <param name="vertexName">Название вершины</param>
            /// <returns>Найденная вершина</returns>
            public GraphVertex FindVertex(int x, int y)
            {
                foreach (var v in Vertices)
                {
                    if (v.x == x && v.y == y)
                    {
                        return v;
                    }
                }

                return null;
            }

            /// <summary>
            /// Добавление ребра
            /// </summary>
            /// <param name="firstName">Имя первой вершины</param>
            /// <param name="secondName">Имя второй вершины</param>
            /// <param name="weight">Вес ребра соединяющего вершины</param>
            public void AddEdge(int x1, int y1, int x2, int y2, int weight)
            {
                var v1 = FindVertex(x1, y1);
                var v2 = FindVertex(x2, y2);
                if (v2 != null && v1 != null)
                {
                    v1.AddEdge(v2, weight);
                    v2.AddEdge(v1, weight);
                }
            }
        }

        /// <summary>
        /// Вершина графа
        /// </summary>
        public class GraphVertex
        {
            /// <summary>
            /// X-координата вершины
            /// </summary>
            public int x { get; }

            /// <summary>
            /// Y-координата вершины
            /// </summary>
            public int y { get; }

            /// <summary>
            /// Список ребер
            /// </summary>
            public List<GraphEdge> Edges { get; }

            /// <summary>
            /// Конструктор
            /// </summary>
            /// <param name="vertexName">Название вершины</param>
            public GraphVertex(int _x, int _y)
            {
                x = _x;
                y = _y;
                Edges = new List<GraphEdge>();
            }

            /// <summary>
            /// Добавить ребро
            /// </summary>
            /// <param name="newEdge">Ребро</param>
            public void AddEdge(GraphEdge newEdge)
            {
                Edges.Add(newEdge);
            }

            /// <summary>
            /// Добавить ребро
            /// </summary>
            /// <param name="vertex">Вершина</param>
            /// <param name="edgeWeight">Вес</param>
            public void AddEdge(GraphVertex vertex, int edgeWeight)
            {
                AddEdge(new GraphEdge(vertex, edgeWeight));
            }
        }

        /// <summary>
        /// Ребро графа
        /// </summary>
        public class GraphEdge
        {
            /// <summary>
            /// Связанная вершина
            /// </summary>
            public GraphVertex ConnectedVertex { get; }

            /// <summary>
            /// Вес ребра
            /// </summary>
            public int EdgeWeight { get; }

            /// <summary>
            /// Конструктор
            /// </summary>
            /// <param name="connectedVertex">Связанная вершина</param>
            /// <param name="weight">Вес ребра</param>
            public GraphEdge(GraphVertex connectedVertex, int weight)
            {
                ConnectedVertex = connectedVertex;
                EdgeWeight = weight;
            }
        }
        /// <summary>
        /// Информация о вершине
        /// </summary>
        public class GraphVertexInfo
        {
            /// <summary>
            /// Вершина
            /// </summary>
            public GraphVertex Vertex { get; set; }

            /// <summary>
            /// Не посещенная вершина
            /// </summary>
            public bool IsUnvisited { get; set; }

            /// <summary>
            /// Сумма весов ребер
            /// </summary>
            public int EdgesWeightSum { get; set; }

            /// <summary>
            /// Предыдущая вершина
            /// </summary>
            public GraphVertex PreviousVertex { get; set; }

            /// <summary>
            /// Конструктор
            /// </summary>
            /// <param name="vertex">Вершина</param>
            public GraphVertexInfo(GraphVertex vertex)
            {
                Vertex = vertex;
                IsUnvisited = true;
                EdgesWeightSum = int.MaxValue;
                PreviousVertex = null;
            }
        }
        /// <summary>
        /// Алгоритм Дейкстры
        /// </summary>
        public class Dijkstra
        {
            Graph graph;

            List<GraphVertexInfo> infos;

            /// <summary>
            /// Конструктор
            /// </summary>
            /// <param name="graph">Граф</param>
            public Dijkstra(Graph graph)
            {
                this.graph = graph;
            }

            /// <summary>
            /// Инициализация информации
            /// </summary>
            void InitInfo()
            {
                infos = new List<GraphVertexInfo>();
                foreach (var v in graph.Vertices)
                {
                    infos.Add(new GraphVertexInfo(v));
                }
            }

            /// <summary>
            /// Получение информации о вершине графа
            /// </summary>
            /// <param name="v">Вершина</param>
            /// <returns>Информация о вершине</returns>
            GraphVertexInfo GetVertexInfo(GraphVertex v)
            {
                foreach (var i in infos)
                {
                    if (i.Vertex.Equals(v))
                    {
                        return i;
                    }
                }

                return null;
            }

            /// <summary>
            /// Поиск непосещенной вершины с минимальным значением суммы
            /// </summary>
            /// <returns>Информация о вершине</returns>
            public GraphVertexInfo FindUnvisitedVertexWithMinSum()
            {
                var minValue = int.MaxValue;
                GraphVertexInfo minVertexInfo = null;
                foreach (var i in infos)
                {
                    if (i.IsUnvisited && i.EdgesWeightSum < minValue)
                    {
                        minVertexInfo = i;
                        minValue = i.EdgesWeightSum;
                    }
                }

                return minVertexInfo;
            }

            /// <summary>
            /// Поиск непосещенной вершины с максимальным значением суммы
            /// </summary>
            /// <returns>Информация о вершине</returns>
            public GraphVertexInfo FindUnvisitedVertexWithMaxSum()
            {
                var maxValue = int.MinValue;
                GraphVertexInfo maxVertexInfo = null;
                foreach (var i in infos)
                {
                    if (i.IsUnvisited && i.EdgesWeightSum > maxValue)
                    {
                        maxVertexInfo = i;
                        maxValue = i.EdgesWeightSum;
                    }
                }

                return maxVertexInfo;
            }

            /// <summary>
            /// Поиск кратчайшего пути по координатам вершин
            /// </summary>
            /// <param name="x1"></param>
            /// <param name="y1"></param>
            /// <param name="x2"></param>
            /// <param name="y2"></param>
            /// <returns></returns>
            public List<GraphVertex> FindShortestPath(int x1, int y1, int x2, int y2)
            {
                return FindShortestPath(graph.FindVertex(x1, y1), graph.FindVertex(x2, y2));
            }

            /// <summary>
            /// Поиск кратчайшего пути по вершинам
            /// </summary>
            /// <param name="startVertex">Стартовая вершина</param>
            /// <param name="finishVertex">Финишная вершина</param>
            /// <returns>Кратчайший путь</returns>
            public List<GraphVertex> FindShortestPath(GraphVertex startVertex, GraphVertex finishVertex)
            {
                InitInfo();
                var first = GetVertexInfo(startVertex);
                first.EdgesWeightSum = 0;
                while (true)
                {
                    var current = FindUnvisitedVertexWithMinSum();
                    if (current == null)
                    {
                        break;
                    }

                    SetSumToNextVertex(current);
                }

                return GetPath(startVertex, finishVertex);
            }

            /// <summary>
            /// Поиск длиннейшего пути по координатам вершин
            /// </summary>
            /// <param name="x1"></param>
            /// <param name="y1"></param>
            /// <param name="x2"></param>
            /// <param name="y2"></param>
            /// <returns></returns>
            public List<GraphVertex> FindLongestPath(int x1, int y1, int x2, int y2)
            {
                return FindLongestPath(graph.FindVertex(x1, y1), graph.FindVertex(x2, y2));
            }

            /// <summary>
            /// Поиск длиннейшего пути по вершинам
            /// </summary>
            /// <param name="startVertex">Стартовая вершина</param>
            /// <param name="finishVertex">Финишная вершина</param>
            /// <returns>Кратчайший путь</returns>
            public List<GraphVertex> FindLongestPath(GraphVertex startVertex, GraphVertex finishVertex)
            {
                InitInfo();
                var first = GetVertexInfo(startVertex);
                first.EdgesWeightSum = 0;
                while (true)
                {
                    var current = FindUnvisitedVertexWithMaxSum();
                    if (current == null)
                    {
                        break;
                    }

                    SetSumToNextVertex(current);
                }

                return GetPath(startVertex, finishVertex);
            }

            /// <summary>
            /// Вычисление суммы весов ребер для следующей вершины
            /// </summary>
            /// <param name="info">Информация о текущей вершине</param>
            void SetSumToNextVertex(GraphVertexInfo info)
            {
                info.IsUnvisited = false;
                foreach (var e in info.Vertex.Edges)
                {
                    var nextInfo = GetVertexInfo(e.ConnectedVertex);
                    var sum = info.EdgesWeightSum + e.EdgeWeight;
                    if (sum < nextInfo.EdgesWeightSum)
                    {
                        nextInfo.EdgesWeightSum = sum;
                        nextInfo.PreviousVertex = info.Vertex;
                    }
                }
            }

            /// <summary>
            /// Формирование пути
            /// </summary>
            /// <param name="startVertex">Начальная вершина</param>
            /// <param name="endVertex">Конечная вершина</param>
            /// <returns>Путь</returns>
            List<GraphVertex> GetPath(GraphVertex startVertex, GraphVertex endVertex)
            {
                List<GraphVertex> path = new List<GraphVertex> { endVertex };
                while (startVertex != endVertex)
                {
                    endVertex = GetVertexInfo(endVertex).PreviousVertex;
                    path.Add(endVertex);
                }

                return path;
            }
        }

        public Graph g = new Graph();
        private Dijkstra dijkstra;

        public bool zap = false;

        public List<GraphVertex> find_shrt_path(int x1, int y1, int x2, int y2)
        {
            dijkstra = new Dijkstra(g);
            var v1 = g.FindVertex(x1, y1);
            var v2 = g.FindVertex(x2, y2);
            return dijkstra.FindShortestPath(v1, v2);
        }

        public List<GraphVertex> find_long_path(int x1, int y1, int x2, int y2)
        {
            dijkstra = new Dijkstra(g);
            var v1 = g.FindVertex(x1, y1);
            var v2 = g.FindVertex(x2, y2);
            return dijkstra.FindLongestPath(v1, v2);
        }
    }
}