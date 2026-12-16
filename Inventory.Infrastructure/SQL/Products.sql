-- Get product by ID
CREATE OR REPLACE FUNCTION public.get_product_by_id(
    p_organization_id bigint,
    p_id bigint
)
RETURNS TABLE (
    "Id" bigint,
    "Name" text,
    "Sku" text,
    "OrganizationId" bigint
)
LANGUAGE sql
STABLE
AS $$
    SELECT p."Id", p."Name", p."Sku", p."OrganizationId"
    FROM public."Products" p
    WHERE p."OrganizationId" = p_organization_id
      AND p."Id" = p_id;
$$;


-- Get product by SKU
CREATE OR REPLACE FUNCTION public.get_product_by_sku(
    p_organization_id bigint,
    p_sku text
)
RETURNS TABLE (
    "Id" bigint,
    "Name" text,
    "Sku" text,
    "OrganizationId" bigint
)
LANGUAGE sql
STABLE
AS $$
    SELECT p."Id", p."Name", p."Sku", p."OrganizationId"
    FROM public."Products" p
    WHERE p."OrganizationId" = p_organization_id
      AND p."Sku" = p_sku;
$$;


-- Create product
CREATE OR REPLACE FUNCTION public.create_product(
    p_organization_id bigint,
    p_name text,
    p_sku text
)
RETURNS TABLE (
    "Id" bigint,
    "Name" text,
    "Sku" text,
    "OrganizationId" bigint
)
LANGUAGE sql
VOLATILE
AS $$
    INSERT INTO public."Products" AS p
        ("OrganizationId", "Name", "Sku")
    VALUES
        (p_organization_id, p_name, p_sku)
    RETURNING p."Id", p."Name", p."Sku", p."OrganizationId";
$$;