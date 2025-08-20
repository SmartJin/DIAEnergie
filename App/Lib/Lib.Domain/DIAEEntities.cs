using System.Data.Entity;
using System.Data.Entity.Infrastructure;

namespace Lib.Domain;

public class DIAEEntities : DbContext
{
	public DbSet<DIAE_privfunc_lang> DIAE_privfunc_lang { get; set; }

	public DbSet<DIAE_privfuncmap> DIAE_privfuncmap { get; set; }

	public DbSet<DIAE_privgrp> DIAE_privgrp { get; set; }

	public DbSet<DIAE_privgrphiermap> DIAE_privgrphiermap { get; set; }

	public DbSet<DIAE_privusergrp> DIAE_privusergrp { get; set; }

	public DbSet<DIAE_slog> DIAE_slog { get; set; }

	public DbSet<DIAE_script> DIAE_script { get; set; }

	public DbSet<DIAE_agusmap> DIAE_agusmap { get; set; }

	public DbSet<DIAE_alarmgroup> DIAE_alarmgroup { get; set; }

	public DbSet<DIAE_cty_lang> DIAE_cty_lang { get; set; }

	public DbSet<DIAE_ebsty_lang> DIAE_ebsty_lang { get; set; }

	public DbSet<DIAE_ebty_lang> DIAE_ebty_lang { get; set; }

	public DbSet<DIAE_tp_lang> DIAE_tp_lang { get; set; }

	public DbSet<DIAE_uspgmap> DIAE_uspgmap { get; set; }

	public DbSet<DIAE_wl_lang> DIAE_wl_lang { get; set; }

	public DbSet<DIAE_pg> DIAE_pg { get; set; }

	public DbSet<DIAE_us> DIAE_us { get; set; }

	public DbSet<DIAE_udctrlprivmap> DIAE_udctrlprivmap { get; set; }

	public DbSet<DIAE_agouttagmap> DIAE_agouttagmap { get; set; }

	public DbSet<DIAE_agtagmap> DIAE_agtagmap { get; set; }

	public DbSet<DIAE_tag> DIAE_tag { get; set; }

	public DbSet<DIAE_energytype> DIAE_energytype { get; set; }

	public DbSet<DIAE_loopmap> DIAE_loopmap { get; set; }

	public DbSet<DIAE_udloopmap> DIAE_udloopmap { get; set; }

	public DbSet<DIAE_udlooptagmap> DIAE_udlooptagmap { get; set; }

	public DbSet<DIAE_paralistmap> DIAE_paralistmap { get; set; }

	public DbSet<DIAE_paralist> DIAE_paralist { get; set; }

	public DbSet<DIAE_alm> DIAE_alm { get; set; }

	public DbSet<DIAE_rlt> DIAE_rlt { get; set; }

	public DbSet<DIAE_bi> DIAE_bi { get; set; }

	public DbSet<DIAE_bii> DIAE_bii { get; set; }

	public DbSet<DIAE_biimap> DIAE_biimap { get; set; }

	public DbSet<DIAE_script_msg> DIAE_script_msg { get; set; }

	public DbSet<DIAE_eccyearmonthlistmap> DIAE_eccyearmonthlistmap { get; set; }

	public DbSet<DIAE_eccoefficient> DIAE_eccoefficient { get; set; }

	public DbSet<DIAE_un_lang> DIAE_un_lang { get; set; }

	public DbSet<DIAE_un> DIAE_un { get; set; }

	public DbSet<DIAE_pgplay> DIAE_pgplay { get; set; }

	public DbSet<DIAE_tcv> DIAE_tcv { get; set; }

	public DbSet<DIAE_hierarchy> DIAE_hierarchy { get; set; }

	public DbSet<DIAE_ecchiermap> DIAE_ecchiermap { get; set; }

	public DbSet<DIAE_demand_mapping> DIAE_demand_mapping { get; set; }

	public DbSet<DIAE_demand_setting> DIAE_demand_setting { get; set; }

	public DbSet<DIAE_tag_group> DIAE_tag_group { get; set; }

	public DbSet<DIAE_tag_group_map> DIAE_tag_group_map { get; set; }

	public DbSet<DIAE_ud_src_btn_group> DIAE_ud_src_btn_group { get; set; }

	public DbSet<DIAE_ud_src_btn_group_map> DIAE_ud_src_btn_group_map { get; set; }

	public DbSet<DIAE_ft> DIAE_ft { get; set; }

	public DbSet<DIAE_eq> DIAE_eq { get; set; }

	public DbSet<DIAE_sts> DIAE_sts { get; set; }

	public DbSet<DIAE_privfunc> DIAE_privfunc { get; set; }

	public DbSet<DIAE_data_d> DIAE_data_d { get; set; }

	public DbSet<DIAE_data_h> DIAE_data_h { get; set; }

	public DbSet<DIAE_data_m> DIAE_data_m { get; set; }

	public DbSet<DIAE_data_y> DIAE_data_y { get; set; }

	public DbSet<DIAE_ast> DIAE_ast { get; set; }

	public DbSet<DIAE_hd> DIAE_hd { get; set; }

	public DbSet<DIAE_hd_cld> DIAE_hd_cld { get; set; }

	public DbSet<DIAE_ebmap> DIAE_ebmap { get; set; }

	public DbSet<DIAE_ebsty> DIAE_ebsty { get; set; }

	public DbSet<DIAE_ebty> DIAE_ebty { get; set; }

	public DbSet<DIAE_udgroup> DIAE_udgroup { get; set; }

	public DbSet<DIAE_udgroupdetail> DIAE_udgroupdetail { get; set; }

	public DbSet<DIAE_udgroupmap> DIAE_udgroupmap { get; set; }

	public DbSet<DIAE_ud> DIAE_ud { get; set; }

	public DbSet<DIAE_ch> DIAE_ch { get; set; }

	public DIAEEntities()
		: base("name=DIAEEntities")
	{
	}

	protected override void OnModelCreating(DbModelBuilder modelBuilder)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		throw new UnintentionalCodeFirstException();
	}
}
