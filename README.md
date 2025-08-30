# ChatStackServer
Simple Chat Webpage 
// Project: ChatStackServer
//
// This project demonstrates a simple chat server & client communication system 
// using HTTP-style message exchange. The main design goal was efficiency 
// and correctness under concurrency.
//
//  Why Stack<T> over List<T>:
//    - We chose ConcurrentStack<T> instead of List<T> because multiple threads 
//      (server handling multiple clients) can safely push/pop messages without 
//      explicit locking.
//    - List<T> is not thread-safe. To use it safely, we'd need lock() blocks, 
//      which add overhead and complexity.
//    - ConcurrentStack<T> provides built-in thread-safe operations with 
//      minimal overhead, avoiding race conditions.
//
//  Memory Management:
//    - By using a stack, old messages naturally fall off if we apply limits.
//    - GC (Garbage Collector) memory usage stays stable because we don’t 
//      allocate large growing collections that never shrink (like a List<T> 
//      can if it grows without trimming).
//    - Each push/pop is O(1), and memory footprint remains bounded and GC-friendly.
//

//  Why Classes for Messages:
//    - Messages are modeled as classes with fields like Id, Content, Timestamp.
//    - This allows us to easily serialize/deserialize them into JSON for 
//      transport between server & client, ensuring consistent structure.
