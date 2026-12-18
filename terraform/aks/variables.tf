variable "service_name" {
  type = string
}

variable "service_short_name" {
  type = string
}

variable "environment_name" {
  type = string
}

variable "environment_short_name" {
  type = string
}

variable "cluster" {
  type = string
}

variable "namespace" {
  type = string
}

variable "resource_group_name" {
  type = string
}

variable "azure_resource_prefix" {
  type = string
}

variable "region" {
  type    = string
  default = "UK South"
}

variable "enable_monitoring" {
  type    = bool
  default = true
}

variable "alert_window_size" {
  type     = string
  nullable = false
  default  = "PT5M"
  validation {
    condition     = contains(["PT1M", "PT5M", "PT15M", "PT30M", "PT1H", "PT6H", "PT12H"], var.alert_window_size)
    error_message = "The alert_window_size must be one of: PT1M, PT5M, PT15M, PT30M, PT1H, PT6H, PT12H"
  }
  description = "The period of time that is used to monitor alert activity e.g. PT1M, PT5M, PT15M, PT30M, PT1H, PT6H, PT12H. The interval between checks is adjusted accordingly."
}

variable "enable_logit" { default = false }

variable "enable_prometheus_monitoring" {
  type    = bool
  default = false
}

variable "deploy_azure_backing_services" {
  type    = string
  default = true
}

variable "docker_image" {
  type = string
}

variable "azure_maintenance_window" { default = null }

variable "api_replicas" {
  type    = number
  default = 1
}

variable "api_max_memory" {
  type    = string
  default = "1Gi"
}

variable "authz_replicas" {
  type    = number
  default = 1
}

variable "authz_max_memory" {
  type    = string
  default = "1Gi"
}

variable "ui_replicas" {
  type    = number
  default = 1
}

variable "worker_replicas" {
  type    = number
  default = 1
}

variable "worker_max_memory" {
  type    = string
  default = "1Gi"
}

variable "postgres_flexible_server_sku" {
  type    = string
  default = "B_Standard_B1ms"
}

variable "postgres_enable_high_availability" {
  type    = bool
  default = false
}

variable "postgres_server_version" {
  type    = string
  default = "17"
}

variable "postgres_azure_storage_mb" {
  type    = number
  default = 32768
}

variable "redis_managed_cache_sku_name" {
  type    = string
  default = "Balanced_B1"
}

# StatusCake variables
variable "ssl_urls" {
  type    = list(string)
  default = []
}

variable "statuscake_extra_urls" {
  type        = list(string)
  description = "List of extra URLs for StatusCake, on top of the internal teacherservices.cloud ones"
  default     = []
}

variable "app_name" { default = null }

variable "app_name_suffix" { default = null }

variable "enable_dfe_analytics_federated_auth" {
  description = "Create the resources in Google cloud for federated authentication and enable in application"
  default     = false
}

variable "run_as_non_root" {
  type        = bool
  default     = true
  description = "Whether to enforce that containers must run as non-root user"
}

# pg_airbyte_enabled used in the postgres module
variable "pg_airbyte_enabled" { default = false }

variable "airbyte_enabled" { default = false }

# wal_threshold is read by the database-replication-monitor workflow, not by terraform
variable "wal_threshold" {
  type        = number
  default     = null
  description = "WAL size in bytes above which the monitor workflow drops the Airbyte replication slot"
}

variable "airbyte_connection_status" {
  type        = string
  default     = "inactive"
  description = "Connection status, either active or inactive"
}

variable "airbyte_environment" {
  type        = string
  default     = null
  description = "Overrides the environment name used for Airbyte. If not set, environment_name will be used"
}

variable "skip_bq_policy_tags" {
  type    = bool
  default = false
}

variable "safe_storage_malware_scan_enabled" {
  type        = bool
  default     = true
  description = "Whether to enable malware scanning on the safe storage account"
}

variable "safe_storage_malware_scan_cap_gb_per_month" {
  type        = number
  default     = null
  description = "The cap on the amount of data to scan for malware per month on the safe storage account"
}

locals {
  app_name_suffix = var.app_name == null ? var.environment_name : var.app_name

  federated_auth_configmap = var.enable_dfe_analytics_federated_auth ? {
    DfeAnalytics__Environment = var.environment_name
    DfeAnalytics__TableId     = module.dfe_analytics[0].bigquery_table_name
    DfeAnalytics__DatasetId   = module.dfe_analytics[0].bigquery_dataset
    DfeAnalytics__ProjectId   = module.dfe_analytics[0].bigquery_project_id
  } : {}

  federated_auth_secrets = var.enable_dfe_analytics_federated_auth ? {
    DfeAnalytics__CredentialsJson = module.dfe_analytics[0].google_cloud_credentials
  } : {}
}
