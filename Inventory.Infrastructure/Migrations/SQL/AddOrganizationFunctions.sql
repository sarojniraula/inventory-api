-- Get organization by ID
CREATE OR REPLACE FUNCTION public.get_organization_by_id(p_id bigint)
RETURNS TABLE ("Id" bigint, "Name" text)
LANGUAGE sql
STABLE
AS $$
    SELECT o."Id", o."Name"
    FROM public."Organizations" o
    WHERE o."Id" = p_id;
$$;


-- Create organization
CREATE OR REPLACE FUNCTION public.create_organization(p_name text)
RETURNS TABLE ("Id" bigint, "Name" text)
LANGUAGE sql
VOLATILE
AS $$
    INSERT INTO public."Organizations" AS o ("Name")
    VALUES (p_name)
    RETURNING o."Id", o."Name";
$$;