using Common.DataTransferObjects;

namespace OpenResearch.Api.Models.Inputs
{
    public class FundsRequestCombinedInputModel
    {
        public FundsRequestInputModel FundsRequest { get; set; }
        public MediumInput? Medium { get; set; }
    }
}
