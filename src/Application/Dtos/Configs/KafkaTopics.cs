using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PSM.Services.Currency.Application.Dtos.Configs
{
    public sealed record KafkaTopics
    {
        public required string AuthorizationResourcesTopic { get; set; }
        public string HealthCheckTopic { get; set; } = null!;
    }
}
