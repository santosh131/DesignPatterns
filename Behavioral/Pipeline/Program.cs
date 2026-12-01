using Pipeline;

Console.WriteLine("-------Pipeline pattern-------");
PipelineOrchestrator pipelineOrchestrator = new PipelineOrchestrator();

pipelineOrchestrator
    .AddStep(new PipelineStep1())
    .AddStep(new PipelineStep2());

pipelineOrchestrator.Execute();

Console.WriteLine("-------Pipeline pattern with decorator-------");
IPipelineStep pipelineStep = new ValidationDecorator(new PipelineStep1());
pipelineStep = new LoggingDecorator(pipelineStep);

pipelineOrchestrator = new PipelineOrchestrator();
pipelineOrchestrator.AddStep(pipelineStep);
pipelineOrchestrator.Execute();