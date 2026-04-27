using MovieLibrary.Models;
using System.Collections.Generic;

namespace MovieLibrary.DataStructures
{
    public class MovieLinkedList
    {
        public class Node
        {
            public Movie Data;
            public Node? Next;    // nullable — last node points to null
            public Node(Movie data) { Data = data; Next = null; }
        }

        private Node? head;       // nullable — empty list has no head
        public int Count { get; private set; } = 0;

        public void Add(Movie movie)
        {
            Node newNode = new Node(movie);
            if (head == null) { head = newNode; }
            else
            {
                Node current = head;
                while (current.Next != null) current = current.Next;
                current.Next = newNode;
            }
            Count++;
        }

        public bool Remove(string movieID)
        {
            if (head == null) return false;
            if (head.Data.MovieID == movieID) { head = head.Next; Count--; return true; }
            Node current = head;
            while (current.Next != null)
            {
                if (current.Next.Data.MovieID == movieID)
                {
                    current.Next = current.Next.Next;
                    Count--;
                    return true;
                }
                current = current.Next;
            }
            return false;
        }

        public List<Movie> ToList()
        {
            List<Movie> result = new List<Movie>();
            Node? current = head;
            while (current != null) { result.Add(current.Data); current = current.Next; }
            return result;
        }

        public void RebuildFrom(List<Movie> movies)
        {
            head = null;
            Count = 0;
            foreach (var movie in movies) Add(movie);
        }
    }
}
