-- Get inventory item by ID
CREATE OR REPLACE FUNCTION public.get_inventory_item_by_id(
    p_organization_id bigint,
    p_id bigint
)
RETURNS SETOF public."InventoryItems"
LANGUAGE sql
STABLE
AS $$
    SELECT i.*
    FROM public."InventoryItems" i
    WHERE i."OrganizationId" = p_organization_id
      AND i."Id" = p_id;
$$;


-- Get inventory item by product and location
CREATE OR REPLACE FUNCTION public.get_inventory_item_by_product_and_location(
    p_organization_id bigint,
    p_product_id bigint,
    p_stock_location_id bigint
)
RETURNS SETOF public."InventoryItems"
LANGUAGE sql
STABLE
AS $$
    SELECT i.*
    FROM public."InventoryItems" i
    WHERE i."OrganizationId" = p_organization_id
      AND i."ProductId" = p_product_id
      AND i."StockLocationId" = p_stock_location_id;
$$;


-- Create inventory item
CREATE OR REPLACE FUNCTION public.create_inventory_item(
    p_organization_id bigint,
    p_product_id bigint,
    p_stock_location_id bigint
)
RETURNS SETOF public."InventoryItems"
LANGUAGE sql
VOLATILE
AS $$
    INSERT INTO public."InventoryItems"
        ("OrganizationId", "ProductId", "StockLocationId",
         "Quantity", "ReservedQuantity")
    VALUES
        (p_organization_id, p_product_id, p_stock_location_id,
         0, 0)
    RETURNING *;
$$;