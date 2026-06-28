using System;
using Microsoft.Xrm.Sdk;

namespace DCFS.EcmSignature
{
    public class EcmSignaturePlugin : IPlugin
    {
        public void Execute(IServiceProvider serviceProvider)
        {
            var context = (IPluginExecutionContext)serviceProvider.GetService(typeof(IPluginExecutionContext));
            var serviceFactory = (IOrganizationServiceFactory)serviceProvider.GetService(typeof(IOrganizationServiceFactory));
            var orgService = serviceFactory.CreateOrganizationService(context.UserId);

            if (!context.InputParameters.Contains("Target") || !(context.InputParameters["Target"] is Entity target)) return;

            bool requiresSignature = target.GetAttributeValue<bool>("dcfs_requiressignature");
            var status = target.GetAttributeValue<OptionSetValue>("dcfs_documentstatus");

            if (requiresSignature && status != null && status.Value == 2) // Ready for Signature
            {
                Entity req = new Entity("dcfs_signaturerequest");
                req["dcfs_documentid"] = new EntityReference("dcfs_document", target.Id);
                req["dcfs_requeststatus"] = new OptionSetValue(1); // Pending
                req["dcfs_requesteddate"] = DateTime.Now;
                orgService.Create(req);

                Entity updateDoc = new Entity("dcfs_document", target.Id);
                updateDoc["dcfs_documentstatus"] = new OptionSetValue(3); // Signature Requested
                orgService.Update(updateDoc);
            }
        }
    }
}
