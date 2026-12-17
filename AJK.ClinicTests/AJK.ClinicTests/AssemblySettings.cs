// Run one test at a time, so the browser windows do not pile up
// and tests do not use the same appointment slots at the same moment.
[assembly: LevelOfParallelism(1)]
