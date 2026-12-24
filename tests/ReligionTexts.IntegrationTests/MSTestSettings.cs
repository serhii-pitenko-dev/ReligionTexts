// Every test works in a database of its own.
[assembly: Parallelize(Scope = ExecutionScope.MethodLevel)]
