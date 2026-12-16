-- Get stock location by ID
CREATE OR REPLACE FUNCTION public.get_stock_location_by_id(
    p_organization_id bigint,
    p_id bigint
)
RETURNS TABLE (
    "Id" bigint,
    "Name" text,
    "OrganizationId" bigint
)
LANGUAGE sql
STABLE
AS $$
    SELECT s."Id", s."Name", s."OrganizationId"
    FROM public."StockLocations" s
    WHERE s."OrganizationId" = p_organization_id
      AND s."Id" = p_id;
$$;


-- Get all stock locations for an organization
CREATE OR REPLACE FUNCTION public.get_stock_locations(
    p_organization_id bigint
)
RETURNS TABLE (
    "Id" bigint,
    "Name" text,
    "OrganizationId" bigint
)
LANGUAGE sql
STABLE
AS $$
    SELECT s."Id", s."Name", s."OrganizationId"
    FROM public."StockLocations" s
    WHERE s."OrganizationId" = p_organization_id
    ORDER BY s."Name", s."Id";
$$;


-- Create stock location
CREATE OR REPLACE FUNCTION public.create_stock_location(
    p_organization_id bigint,
    p_name text
)
RETURNS TABLE (
    "Id" bigint,
    "Name" text,
    "OrganizationId" bigint
)
LANGUAGE sql
VOLATILE
AS $$
    INSERT INTO public."StockLocations" AS s
        ("OrganizationId", "Name")
    VALUES
        (p_organization_id, p_name)
    RETURNING s."Id", s."Name", s."OrganizationId";
$$;