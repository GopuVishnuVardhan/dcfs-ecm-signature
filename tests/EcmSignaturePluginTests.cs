using System;
using Microsoft.Xrm.Sdk;
using Moq;
using Xunit;
using DCFS.EcmSignature;

namespace DCFS.EcmSignature.Tests
{
    public class EcmSignaturePluginTests
    {
        [Fact]
        public void Execute_ShouldCreateSignatureRequest_WhenReady()
        {
            var target = new Entity("dcfs_document", Guid.NewGuid());
            target["dcfs_requiressignature"] = true;
            target["dcfs_documentstatus"] = new OptionSetValue(2); // Ready

            var serviceMock = new Mock<IOrganizationService>();
            var contextMock = new Mock<IPluginExecutionContext>();
            contextMock.Setup(c => c.InputParameters).Returns(new ParameterCollection { { "Target", target } });

            var factoryMock = new Mock<IOrganizationServiceFactory>();
            factoryMock.Setup(f => f.CreateOrganizationService(It.IsAny<Guid?>())).Returns(serviceMock.Object);

            var serviceProviderMock = new Mock<IServiceProvider>();
            serviceProviderMock.Setup(s => s.GetService(typeof(IPluginExecutionContext))).Returns(contextMock.Object);
            serviceProviderMock.Setup(s => s.GetService(typeof(IOrganizationServiceFactory))).Returns(factoryMock.Object);

            var plugin = new EcmSignaturePlugin();
            plugin.Execute(serviceProviderMock.Object);

            serviceMock.Verify(s => s.Create(It.Is<Entity>(e => e.LogicalName == "dcfs_signaturerequest")), Times.Once);
            serviceMock.Verify(s => s.Update(It.Is<Entity>(e => e.LogicalName == "dcfs_document")), Times.Once);
        }
    }
}
